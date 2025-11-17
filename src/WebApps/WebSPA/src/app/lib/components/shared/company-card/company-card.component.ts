import { CommonModule } from '@angular/common';
import { Component, EventEmitter, HostListener, Input, Output } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { ButtonComponent } from '@lib/components/shared/button/button.component';
import { Company } from '@lib/interfaces';
import {
  InvestmentPreferencePipe,
  InvestmentSizePipe,
  InvestmentStagePipe,
} from '@lib/pipes/associated-user-type.pipe';
import { TranslateModule } from '@ngx-translate/core';
import { CardComponent } from '../card/card.component';
import { ConfirmDialogComponent } from '../confirm-dialog/confirm-dialog.component';

@Component({
  selector: 'app-company-card',
  standalone: true,
  imports: [
    CommonModule,
    TranslateModule,
    CardComponent,
    ConfirmDialogComponent,
    RouterModule,
    InvestmentPreferencePipe,
    InvestmentSizePipe,
    InvestmentStagePipe,
    ButtonComponent,
  ],
  templateUrl: './company-card.component.html',
  styleUrl: './company-card.component.css',
})
export class CompanyCardComponent {
  constructor(private router: Router) {}
  @Input({ required: true }) company!: Company;
  @Input() isPublicProfile = false;
  @Input() showJoinClaimButtons = true;
  @Input() cardClass = '';
  @Input() isEcosystem = false;
  @Input() isEco = false;
  @Input() hideAllActions = false;

  @Output() onLeave = new EventEmitter<string>();
  @Output() onCancelClaim = new EventEmitter<string>();
  @Output() onClaim = new EventEmitter<Company>();
  @Output() onJoin = new EventEmitter<Company>();
  @Output() onView = new EventEmitter<Company>();
  @Output() onFavourite = new EventEmitter<string>(); // Emits company ID

  activeDropdown: string | null = null;
  showConfirmDialog = false;
  showDeclineClaimConfirmDialog = false;

  isCategoriesExpanded = false;
  isIndustriesExpanded = false;
  isDescriptionExpanded = false;
  private isMouseInside = false;

  // === CATEGORIES ===
  get categories() {
    return this.company?.companyCategories ?? [];
  }
  get hasCategories() {
    return this.categories.length > 0;
  }
  get visibleCategories() {
    return this.isCategoriesExpanded ? this.categories : this.categories.slice(0, 2);
  }
  get showCategoriesMore() {
    return this.categories.length > 2 && !this.isCategoriesExpanded;
  }
  get categoriesMoreCount() {
    return this.categories.length - 2;
  }
  expandCategories() {
    this.isCategoriesExpanded = true;
  }

  // === INDUSTRIES ===
  get industries() {
    return this.company.companyIndustries ?? [];
  }
  get hasIndustries() {
    return this.industries.length > 0;
  }
  get visibleIndustries() {
    return this.isIndustriesExpanded ? this.industries : this.industries.slice(0, 3);
  }
  get showIndustriesMore() {
    return this.industries.length > 3 && !this.isIndustriesExpanded;
  }
  get industriesMoreCount() {
    return this.industries.length - 3;
  }
  expandIndustries() {
    this.isIndustriesExpanded = true;
  }

  // === DESCRIPTION ===
  get description() {
    return this.company.description ?? '';
  }
  get hasDescription() {
    return this.description.trim().length > 0;
  }
  get isLongDescription() {
    return this.description.length > 200;
  }
  get shouldShowReadMore() {
    return this.hasDescription && this.isLongDescription && !this.isDescriptionExpanded;
  }
  get displayedDescription() {
    if (!this.hasDescription) return '';
    if (!this.isLongDescription || this.isDescriptionExpanded) return this.description;
    return this.description.substring(0, 200) + '...';
  }
  expandDescription() {
    this.isDescriptionExpanded = true;
  }

  // === ACTIONS ===
  toggleDropdown(event: Event) {
    event.stopPropagation();
    this.activeDropdown = this.activeDropdown === this.company.id ? null : this.company.id;
  }

  openLeaveConfirmation(event: Event) {
    event.preventDefault();
    this.showConfirmDialog = true;
  }

  openCancelClaimConfirmation(event: Event) {
    event.preventDefault();
    this.showDeclineClaimConfirmDialog = true;
  }

  onClaimCompany() {
    this.onClaim.emit(this.company);
  }

  onJoinCompany() {
    this.onJoin.emit(this.company);
  }

  onViewCompany() {
    this.onView.emit(this.company);
  }
  navigateToCompanyDetail() {
    this.router.navigate(['ecosystem/company-detail', this.company.id]);
  }
  onFavouriteClick(event: Event) {
    event.stopPropagation();
    this.onFavourite.emit(this.company.id);
  }

  // === DIALOG HANDLERS ===
  handleLeaveConfirm() {
    this.onLeave.emit(this.company.id); // ← Emit ID
    this.closeDialogs();
  }

  handleDeclineClaimConfirm() {
    this.onCancelClaim.emit(this.company.id); // ← Emit ID
    this.closeDialogs();
  }

  handleDialogCancel() {
    this.closeDialogs();
  }

  private closeDialogs() {
    this.showConfirmDialog = false;
    this.showDeclineClaimConfirmDialog = false;
    this.activeDropdown = null;
  }

  protected getNextVisibleIndex<T extends { title?: string | null }>(arr: T[], currentIdx: number): number {
    for (let i = currentIdx + 1; i < arr.length; i++) {
      if (arr[i].title?.trim()) {
        return i;
      }
    }
    return arr.length;
  }

  @HostListener('mouseenter')
  onMouseEnter() {
    this.isMouseInside = true;
  }

  @HostListener('mouseleave')
  onMouseLeave() {
    this.isMouseInside = false;
    setTimeout(() => {
      if (!this.isMouseInside) {
        this.isCategoriesExpanded = false;
        this.isIndustriesExpanded = false;
        this.isDescriptionExpanded = false;
        this.activeDropdown = null;
      }
    }, 150);
  }
}
