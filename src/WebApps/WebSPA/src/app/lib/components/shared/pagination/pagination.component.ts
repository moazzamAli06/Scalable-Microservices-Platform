import { CommonModule } from '@angular/common';
import {
  Component,
  EventEmitter,
  Input,
  OnChanges,
  OnInit,
  Output,
  SimpleChanges,
} from '@angular/core';
import { NgxPaginationModule } from 'ngx-pagination';

@Component({
  selector: 'app-pagination',
  standalone: true,
  imports: [CommonModule, NgxPaginationModule],
  templateUrl: './pagination.component.html',
  styleUrl: './pagination.component.css',
})
export class PaginationComponent implements OnInit, OnChanges {
  // Inputs from parent
  @Input() currentPage: number = 1;
  @Input() totalItems: number = 0;
  @Input() itemsPerPage: number = 10;
  @Input() totalPages: number = 0;


  // Output to notify parent of page change
  @Output() pageChange = new EventEmitter<number>();

  // Dummy array required by ngx-pagination to calculate pages
  dummy: any[] = [];

  ngOnInit(): void {
    this.updateDummyArray();
  }

  ngOnChanges(changes: SimpleChanges): void {
    this.updateDummyArray();
  }

  private updateDummyArray(): void {
    // This forces ngx-pagination to calculate correct number of pages
    this.dummy = this.totalItems > 0 ? Array(this.totalItems) : [];

    // Auto-correct currentPage if it's beyond valid range
    const totalPages = Math.ceil(this.totalItems / this.itemsPerPage) || 1;
    if (this.currentPage > totalPages) {
      this.currentPage = totalPages;
      this.pageChange.emit(this.currentPage);
    }
  }

  onPageChanged(page: number): void {
    if (page !== this.currentPage) {
      this.currentPage = page;
      this.pageChange.emit(page);
    }
  }
}