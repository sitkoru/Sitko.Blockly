if (!window.SitkoEditorJS) {
  window.SitkoEditorJS = {
    editors: {},
    instances: {},
    timeouts: {},
    init: function (id, instance, data, tools, i18n, antiForgeryToken) {
      if (!document.getElementById('sitko-editorjs-table-toolbox-style')) {
        const style = document.createElement('style');
        style.id = 'sitko-editorjs-table-toolbox-style';
        style.textContent = '.tc-toolbox { z-index: 10; }';
        document.head.appendChild(style);
      }
      window.SitkoEditorJS.instances[id] = instance;
      const editorConfig = {
        holder: id,
        minHeight: 0,
        data: data,
        tools: {},
        onChange: function () {
          if (window.SitkoEditorJS.timeouts[id]) {
            clearTimeout(window.SitkoEditorJS.timeouts[id]);
          }
          window.SitkoEditorJS.timeouts[id] = setTimeout(function () {
            delete window.SitkoEditorJS.timeouts[id];
            window.SitkoEditorJS.editors[id].save().then(function (outputData) {
              const stream = DotNet.createJSStreamReference(new Blob([JSON.stringify(outputData)]));
              window.SitkoEditorJS.instances[id].invokeMethodAsync('OnSave', stream)
                .catch(error => console.error('EditorJS data transfer failed', error));
            }).catch(function (error) {
              console.error('EditorJS save failed', error);
            });
          }, 300); // ponytail: fixed debounce, make it a config option if an app ever needs to tune it
        }
      };
      if (i18n) {
        editorConfig.i18n = {messages: i18n};
      }
      for (const tool of tools) {
        const config = tool.config || {};
        if (config.endpoints) {
          config.additionalRequestHeaders = {RequestVerificationToken: antiForgeryToken};
        }
        let toolClass = window[tool.className];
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
        editorConfig.tools[tool.key] = {class: toolClass, config: config};
      }
      window.SitkoEditorJS.editors[id] = new EditorJS(editorConfig);
    },
    render: function (id, data) {
      const editor = window.SitkoEditorJS.editors[id];
      if (editor) {
        editor.isReady.then(function () {
          editor.render(data);
        });
      }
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
    }
  };
}
