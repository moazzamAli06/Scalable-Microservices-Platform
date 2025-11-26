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
import { TranslateModule } from '@ngx-translate/core';
import { NgxPaginationModule } from 'ngx-pagination';

@Component({
  selector: 'app-pagination',
  standalone: true,
  imports: [CommonModule, NgxPaginationModule, TranslateModule],
  templateUrl: './pagination.component.html',
  styleUrl: './pagination.component.css',
})
export class PaginationComponent implements OnInit, OnChanges {
  @Input() currentPage: number = 1;
  @Input() totalItems: number = 0;
  @Input() itemsPerPage: number = 10;
  @Input() paginationId: string = 'default';

  @Output() pageChange = new EventEmitter<number>();

  dummy: any[] = [];

  ngOnInit(): void {
    this.updatePaginationState();
  }

  ngOnChanges(_: SimpleChanges): void {
    this.updatePaginationState();
  }

  private updatePaginationState(): void {
    this.dummy = this.totalItems > 0 ? Array.from({ length: this.totalItems }) : [];

    const maxPage = Math.ceil(this.totalItems / this.itemsPerPage) || 1;
    if (this.currentPage > maxPage) {
      this.currentPage = maxPage;
      this.pageChange.emit(this.currentPage);
    } else if (this.currentPage < 1) {
      this.currentPage = 1;
      this.pageChange.emit(this.currentPage);
    }
  }

  onPageChange(page: number): void {
    this.currentPage = page;
    this.pageChange.emit(page);
  }
}