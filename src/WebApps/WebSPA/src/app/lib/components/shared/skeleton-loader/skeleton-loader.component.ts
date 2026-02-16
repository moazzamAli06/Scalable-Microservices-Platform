import { CommonModule } from '@angular/common';
import { Component, Input, OnInit } from '@angular/core';

@Component({
  selector: 'app-skeleton-loader',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './skeleton-loader.component.html',
  styleUrl: './skeleton-loader.component.css',
})
export class SkeletonLoaderComponent implements OnInit {
  @Input() count = 1; // Number of placeholders to display
  @Input() type: 'card' | 'circle' | 'ecosystem' | 'account' | 'edit-business' = 'card'; // Type of loader
  @Input() for = '';
  placeholders = Array(this.count);

  ngOnInit(): void {
    this.placeholders = Array(this.count);
  }
}
