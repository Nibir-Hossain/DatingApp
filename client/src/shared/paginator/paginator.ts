import { Component, computed, input, model, output } from '@angular/core';

@Component({
  selector: 'app-paginator',
  imports: [],
  templateUrl: './paginator.html',
  styleUrl: './paginator.css',
})
export class Paginator {
  pageNumber = model(1);
  pageSize = model(5);

  totalCount = input(0);
  totalPages = input(0);
  pageSizeOptions = input([5, 10, 20, 50]);

  lastItemIndex = computed(() => {
    return Math.min(this.pageNumber() * this.pageSize(), this.totalCount());
  });

  pageChange = output<{ pageNumber: number; pageSize: number }>();

  onPageChange(newPageNumber?: number, newPageSize?: EventTarget | null) {
    if (newPageNumber) this.pageNumber.set(newPageNumber);
    if (newPageSize) {
      var size = Number((newPageSize as HTMLSelectElement).value);
      this.pageSize.set(size);
    }
    this.pageChange.emit({ pageNumber: this.pageNumber(), pageSize: this.pageSize() });
  }
}
