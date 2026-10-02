window.SitkoFiles = class {
  static get toolbox() { return {title: 'Files'}; }
  constructor({data, api, block, config}) {
    this.files = [...(data?.files || [])];
    this.api = api;
    this.block = block;
    this.config = config;
  }
  render() {
    const root = document.createElement('div');
    root.className = 'sitko-block-tool';
    const list = document.createElement('div');
    const draw = () => {
      list.replaceChildren();
      this.files.forEach((file, index) => {
        const row = document.createElement('div');
        const name = document.createElement('span');
        name.textContent = file.filename || file.fileName || file.url;
        const remove = document.createElement('button');
        remove.type = 'button';
        remove.textContent = this.api.i18n.t('Remove file');
        remove.addEventListener('click', () => {
          this.files.splice(index, 1);
          draw();
          this.block.dispatchChange();
        });
        row.append(name, remove);
        list.append(row);
      });
    };
    draw();
    const upload = document.createElement('input');
    upload.type = 'file';
    upload.hidden = !this.config.uploadUrl;
    upload.setAttribute('aria-label', this.api.i18n.t('Add file'));
    const error = document.createElement('div');
    upload.addEventListener('change', async () => {
      const file = upload.files?.[0];
      if (!file) return;
      error.textContent = '';
      const body = new FormData();
      body.append('attachment', file);
      try {
        const response = await fetch(this.config.uploadUrl, {
          method: 'POST',
          headers: {'RequestVerificationToken': this.config.requestVerificationToken || ''},
          body
        });
        const result = await response.json();
        if (!response.ok || result.success !== 1 || !result.file) throw new Error('Upload failed');
        this.files.push(result.file);
        draw();
        this.block.dispatchChange();
      } catch (exception) {
        error.textContent = this.api.i18n.t('Upload failed');
      }
      upload.value = '';
    });
    root.append(list, upload, error);
    return root;
  }
  save() { return {files: this.files}; }
};
