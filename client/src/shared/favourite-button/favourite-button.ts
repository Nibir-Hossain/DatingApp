import { Component, input, output } from '@angular/core';

@Component({
  selector: 'app-favourite-button',
  imports: [],
  templateUrl: './favourite-button.html',
  styleUrl: './favourite-button.css',
})
export class FavouriteButton {
  isDisabled = input<boolean>();
  isSelected = input<boolean>();

  onButtonClick = output<Event>();

  onClick(event: Event) {
    this.onButtonClick.emit(event);
  }
}
