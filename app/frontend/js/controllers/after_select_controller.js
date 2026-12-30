import { Controller } from '@hotwired/stimulus';

export default class extends Controller {
  static targets = ['next', 'unit'];

  selected(event) {
    const { selected } = event.detail;

    this.fillUnit(selected.dataset.unit ?? '');

    // Wait a frame so that a Tab keypress doesn't move focus on again
    requestAnimationFrame(() => this.nextTarget.focus());
  }

  fillUnit(unit) {
    if (!this.hasUnitTarget) return;

    const { value } = this.unitTarget;
    if (value && value !== this.filledUnit) return; // you typed this one

    this.unitTarget.value = this.filledUnit = unit;
  }
}
