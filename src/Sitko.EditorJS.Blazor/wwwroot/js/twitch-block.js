window.SitkoTwitch = class {
  static get toolbox() { return {title: 'Twitch'}; }
  constructor({data, api, block}) {
    this.data = {...data};
    this.api = api;
    this.block = block;
  }
  render() {
    const root = document.createElement('div');
    root.className = 'sitko-block-tool';
    for (const [name, label] of [['videoId','Video ID'],['channelId','Channel ID'],['collectionId','Collection ID']]) {
      const row = document.createElement('label');
      row.textContent = this.api.i18n.t(label);
      const input = document.createElement('input');
      input.type = 'text';
      input.value = this.data[name] ?? '';
      input.addEventListener('input', () => {
        this.data[name] = input.value;
        this.block.dispatchChange();
      });
      row.append(input);
      root.append(row);
    }
    return root;
  }
  save() { return this.data; }
};
