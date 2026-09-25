window.DemoCustomBlockTool = class {
  static get toolbox() {
    return {title: 'Demo custom block', icon: '<svg width="18" height="18" viewBox="0 0 18 18"><rect x="2" y="3" width="14" height="12" rx="2" fill="none" stroke="currentColor" stroke-width="2"/><path d="M5 7h8M5 10h6" stroke="currentColor" stroke-width="2"/></svg>'};
  }

  constructor({data, config, block}) {
    this.data = data || {};
    this.config = config || {};
    this.block = block;
  }

  render() {
    const input = document.createElement('textarea');
    input.className = 'cdx-input';
    input.setAttribute('aria-label', 'Demo custom block text');
    input.placeholder = this.config.placeholder || 'Enter custom block text';
    input.value = this.data.text || '';
    input.addEventListener('input', () => this.block.dispatchChange());
    return input;
  }

  save(input) {
    return {text: input.value};
  }
};
