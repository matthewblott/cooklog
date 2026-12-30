import { Controller } from '@hotwired/stimulus';

export default class extends Controller {
  static targets = ['input', 'list'];
  static values = { url: String };

  disconnect() {
    this.cancel();
  }

  search() {
    this.cancel();
    this.timer = setTimeout(() => this.load(), 200);
  }

  cancel() {
    clearTimeout(this.timer);
    this.request?.abort();
  }

  async load() {
    const query = this.inputTarget.value.trim();
    if (query.length < 2) return this.listTarget.replaceChildren();

    this.request = new AbortController();
    const url = `${this.urlValue}?query=${encodeURIComponent(query)}`;

    try {
      const response = await fetch(url, { signal: this.request.signal });
      if (response.ok && !response.redirected) {
        this.listTarget.innerHTML = await response.text();
      }
    } catch (error) {
      if (error.name !== 'AbortError') throw error;
    }
  }
}
