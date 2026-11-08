import { Component, input, output } from '@angular/core';

@Component({
  selector: 'app-delete-button',
  imports: [],
  templateUrl: './delete-button.html',
  styleUrl: './delete-button.css',
})
export class DeleteButton {
  isDisabled = input<boolean>();

  onButtonClick = output<Event>();

  onClick(event: Event) {
    this.onButtonClick.emit(event);
  }
}
