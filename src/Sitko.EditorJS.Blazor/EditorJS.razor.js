if (!window.SitkoEditorJS) {
  window.SitkoEditorJS = {
    editors: {},
    instances: {},
    timeouts: {},
    pendingSaves: {},
    saveFunctions: {},
    init: function (id, instance, data, tools, i18n, antiForgeryToken) {
      if (!document.getElementById('sitko-editorjs-table-toolbox-style')) {
        const style = document.createElement('style');
        style.id = 'sitko-editorjs-table-toolbox-style';
        style.textContent = '.tc-toolbox { z-index: 10; }';
        document.head.appendChild(style);
      }
      window.SitkoEditorJS.instances[id] = instance;
      const preservedRichText = new Map();
      const safeHtml = (html, api) => {
        if (typeof html !== 'string') return html;
        const cleaned = api.sanitizer.clean(html, {
          a: {href: true}, b: {}, strong: {}, i: {}, em: {}, u: {}, s: {}, mark: {},
          br: {}, p: {}, div: {}, span: {}, ul: {}, ol: {}, li: {}, blockquote: {}, code: {}
        });
        const template = document.createElement('template');
        template.innerHTML = cleaned;
        for (const link of template.content.querySelectorAll('a[href]')) {
          const href = link.getAttribute('href')?.trim() || '';
          if (!/^(https?:\/\/|\/(?!\/)|#)/i.test(href)) link.removeAttribute('href');
        }
        return template.innerHTML;
      };
      const save = async () => {
        const outputData = await window.SitkoEditorJS.editors[id].save();
        for (const block of outputData.blocks) {
          Object.assign(block.data, preservedRichText.get(block.id));
        }
        const stream = DotNet.createJSStreamReference(new Blob([JSON.stringify(outputData)]));
        await window.SitkoEditorJS.instances[id].invokeMethodAsync('OnSave', stream);
      };
      window.SitkoEditorJS.saveFunctions[id] = () => {
        const previous = window.SitkoEditorJS.pendingSaves[id] || Promise.resolve();
        const pending = previous.catch(() => {}).then(save);
        window.SitkoEditorJS.pendingSaves[id] = pending;
        return pending;
      };
      const editorConfig = {
        holder: id,
        minHeight: 0,
        data: data,
        tools: {},
        tunes: ['visibility'],
        onChange: function () {
          if (window.SitkoEditorJS.timeouts[id]) {
            clearTimeout(window.SitkoEditorJS.timeouts[id]);
          }
          window.SitkoEditorJS.timeouts[id] = setTimeout(function () {
            delete window.SitkoEditorJS.timeouts[id];
            window.SitkoEditorJS.saveFunctions[id]().catch(function (error) {
              console.error('EditorJS save failed', error);
            });
          }, 300);
        }
      };
      if (i18n) {
        editorConfig.i18n = {messages: i18n};
      }
      editorConfig.tools.visibility = class {
        static get isTune() { return true; }
        constructor({api, data, block}) {
          this.api = api;
          this.block = block;
          this.visible = data?.visible !== false;
        }
        updateAppearance() {
          this.wrapper?.classList.toggle('sitko-hidden-block', !this.visible);
        }
        wrap(blockContent) {
          this.wrapper = document.createElement('div');
          this.wrapper.setAttribute('data-hidden-label', this.api.i18n.t('Hidden block'));
          this.wrapper.append(blockContent);
          this.updateAppearance();
          return this.wrapper;
        }
        render() {
          return {
            icon: '<svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M2 12s4-7 10-7 10 7 10 7-4 7-10 7S2 12 2 12Z"/><circle cx="12" cy="12" r="3"/></svg>',
            label: this.api.i18n.t(this.visible ? 'Hide block' : 'Show block'),
            closeOnActivate: true,
            onActivate: () => {
              this.visible = !this.visible;
              this.updateAppearance();
              this.block.dispatchChange();
            }
          };
        }
        save() { return this.visible ? undefined : {visible: false}; }
      };
      for (const tool of tools) {
        const config = tool.config || {};
        if (config.endpoints) {
          config.additionalRequestHeaders = {RequestVerificationToken: antiForgeryToken};
        }
        if (tool.className === 'SitkoFiles' || tool.className === 'Quote') {
          config.requestVerificationToken = antiForgeryToken;
        }
        let toolClass = window[tool.className];
        if (tool.className === 'Paragraph') {
          toolClass = class extends toolClass {
            constructor(options) {
              super({...options, data: {...options.data, text: safeHtml(options.data?.text, options.api)}});
              this.originalText = options.data?.text;
              this.blockId = options.block.id;
              this.paragraphApi = options.api;
            }
            render() {
              const element = super.render();
              this.element = element;
              this.initialHtml = element.innerHTML;
              return element;
            }
            async save(content) {
              const saved = await super.save(content);
              if (this.originalText !== undefined && this.element.innerHTML === this.initialHtml) {
                preservedRichText.set(this.blockId, {text: this.originalText});
              } else {
                preservedRichText.set(this.blockId, {text: safeHtml(this.element.innerHTML, this.paragraphApi)});
              }
              return saved;
            }
            validate(saved) {
              return this.originalText !== undefined && this.element.innerHTML === this.initialHtml ||
                super.validate(saved);
            }
          };
        }
        if (tool.className === 'Quote') {
          toolClass = class extends toolClass {
            constructor(options) {
              super({...options, data: {
                ...options.data,
                text: safeHtml(options.data?.text, options.api),
                caption: safeHtml(options.data?.caption, options.api)
              }});
              this.originalText = options.data?.text;
              this.originalCaption = options.data?.caption;
              this.blockId = options.block.id;
              this.originalLink = options.data?.link;
              this.link = this.originalLink ?? '';
              this.linkEdited = false;
              this.picture = options.data?.picture ?? null;
              this.blockApi = options.block;
              this.quoteApi = options.api;
              this.uploadUrl = options.config.uploadUrl;
              this.requestVerificationToken = options.config.requestVerificationToken;
            }
            render() {
              const element = super.render();
              const editable = element.querySelectorAll('[contenteditable]');
              this.quoteText = editable[0];
              this.quoteCaption = editable[1];
              this.initialTextHtml = this.quoteText?.innerHTML;
              this.initialCaptionHtml = this.quoteCaption?.innerHTML;
              const extras = document.createElement('div');
              extras.className = 'sitko-block-tool sitko-quote-tool';
              const label = document.createElement('label');
              label.textContent = this.quoteApi.i18n.t('Quote link');
              const link = document.createElement('input');
              link.type = 'url';
              link.value = this.link;
              link.addEventListener('input', () => {
                this.link = link.value;
                this.linkEdited = true;
                this.blockApi.dispatchChange();
              });
              label.append(link);
              const picture = document.createElement('input');
              picture.type = 'file';
              picture.hidden = true;
              picture.accept = 'image/*';
              picture.setAttribute('aria-label', this.quoteApi.i18n.t('Quote picture'));
              const choose = document.createElement('button');
              choose.type = 'button';
              choose.hidden = !this.uploadUrl;
              choose.textContent = this.quoteApi.i18n.t('Choose picture');
              choose.addEventListener('click', () => picture.click());
              const current = document.createElement('span');
              current.setAttribute('aria-live', 'polite');
              const showPicture = () => {
                current.textContent = this.picture?.filename || this.picture?.fileName || '';
                current.hidden = !this.picture;
                remove.hidden = !this.picture;
              };
              const remove = document.createElement('button');
              remove.type = 'button';
              remove.textContent = this.quoteApi.i18n.t('Remove picture');
              remove.addEventListener('click', () => {
                this.picture = null;
                showPicture();
                this.blockApi.dispatchChange();
              });
              showPicture();
              const error = document.createElement('div');
              picture.addEventListener('change', async () => {
                const file = picture.files?.[0];
                if (!file) return;
                const body = new FormData();
                body.append('image', file);
                error.textContent = '';
                try {
                  const response = await fetch(this.uploadUrl, {
                    method: 'POST',
                    headers: {'RequestVerificationToken': this.requestVerificationToken || ''},
                    body
                  });
                  const result = await response.json();
                  if (!response.ok || result.success !== 1 || !result.file) throw new Error('Upload failed');
                  this.picture = result.file;
                  showPicture();
                  this.blockApi.dispatchChange();
                } catch (exception) {
                  error.textContent = this.quoteApi.i18n.t('Upload failed');
                }
                picture.value = '';
              });
              extras.append(label, choose, current, picture, remove, error);
              element.append(extras);
              return element;
            }
            async save(content) {
              const saved = {...await super.save(content), link: this.link, picture: this.picture};
              const preserved = {
                link: this.linkEdited ? this.link : this.originalLink,
                picture: this.picture,
                text: this.originalText !== undefined && this.quoteText?.innerHTML === this.initialTextHtml
                  ? this.originalText : safeHtml(this.quoteText?.innerHTML, this.quoteApi),
                caption: this.originalCaption !== undefined && this.quoteCaption?.innerHTML === this.initialCaptionHtml
                  ? this.originalCaption : safeHtml(this.quoteCaption?.innerHTML, this.quoteApi)
              };
              preservedRichText.set(this.blockId, preserved);
              return saved;
            }
          };
        }
        if (tool.className === 'SimpleImage') {
          toolClass = class extends toolClass {
            constructor(options) {
              const blocks = options.api.blocks;
              blocks.stretchBlock = (index, status = true) => {
                const block = blocks.getBlockByIndex(index);
                if (block) block.stretched = status;
              };
              super(options);
            }
          };
        }
        if (tool.className === 'ImageGallery') {
          toolClass = class extends toolClass {
            constructor(options) {
              super({...options, config: {...options.config,
                maxElementCount: Math.max(options.config?.maxElementCount ?? 10, options.data?.files?.length ?? 0)
              }});
              this.blockApi = options.block;
              this.data.autoCycle = options.data?.autoCycle ?? true;
              this.data.autoCycleIntervalSeconds = options.data?.autoCycleIntervalSeconds ?? 2;
            }
            styleToggled(style) {
              const previousStyle = this.data?.style;
              super.styleToggled(style);
              if (this.blockApi && this.data.style !== previousStyle) {
                this.blockApi.dispatchChange();
              }
            }
            renderSettings() {
              const settings = document.createElement('div');
              settings.append(super.renderSettings());

              const autoplayLabel = document.createElement('label');
              autoplayLabel.style.cssText = 'display:flex;align-items:center;justify-content:space-between;gap:8px;padding:6px 8px';
              autoplayLabel.textContent = this.api.i18n.t('Autoplay');
              const autoplay = document.createElement('input');
              autoplay.type = 'checkbox';
              autoplay.checked = this.data.autoCycle;
              autoplayLabel.append(autoplay);

              const intervalLabel = document.createElement('label');
              intervalLabel.style.cssText = autoplayLabel.style.cssText;
              intervalLabel.textContent = this.api.i18n.t('Interval (seconds)');
              const interval = document.createElement('input');
              interval.type = 'number';
              interval.min = '1';
              interval.max = '60';
              interval.step = '1';
              interval.style.width = '48px';
              interval.value = String(this.data.autoCycleIntervalSeconds);
              interval.disabled = !autoplay.checked;
              intervalLabel.append(interval);

              autoplay.addEventListener('change', () => {
                this.data.autoCycle = autoplay.checked;
                interval.disabled = !autoplay.checked;
                this.blockApi.dispatchChange();
              });
              interval.addEventListener('change', () => {
                const seconds = interval.valueAsNumber;
                if (!Number.isFinite(seconds)) {
                  interval.value = String(this.data.autoCycleIntervalSeconds);
                  return;
                }
                const validSeconds = Math.min(60, Math.max(1, Math.round(seconds)));
                interval.value = String(validSeconds);
                if (validSeconds !== this.data.autoCycleIntervalSeconds) {
                  this.data.autoCycleIntervalSeconds = validSeconds;
                  this.blockApi.dispatchChange();
                }
              });

              settings.append(autoplayLabel, intervalLabel);
              return settings;
            }
          };
        }
        editorConfig.tools[tool.key] = {class: toolClass, config: config};
      }
      const editor = new EditorJS(editorConfig);
      window.SitkoEditorJS.editors[id] = editor;
      return editor.isReady;
    },
    render: function (id, data) {
      const editor = window.SitkoEditorJS.editors[id];
      if (editor) {
        editor.isReady.then(function () {
          editor.render(data);
        });
      }
    },
    flush: function (id) {
      if (window.SitkoEditorJS.timeouts[id]) {
        clearTimeout(window.SitkoEditorJS.timeouts[id]);
        delete window.SitkoEditorJS.timeouts[id];
      }
      return window.SitkoEditorJS.saveFunctions[id]?.();
    },
    destroy: function (id) {
      if (window.SitkoEditorJS.timeouts[id]) {
        clearTimeout(window.SitkoEditorJS.timeouts[id]);
        delete window.SitkoEditorJS.timeouts[id];
      }
      const editor = window.SitkoEditorJS.editors[id];
      if (editor) {
        editor.destroy();
        delete window.SitkoEditorJS.editors[id];
      }
      delete window.SitkoEditorJS.instances[id];
      delete window.SitkoEditorJS.pendingSaves[id];
      delete window.SitkoEditorJS.saveFunctions[id];
    }
  };
}
