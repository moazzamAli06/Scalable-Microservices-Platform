import { CommonModule } from '@angular/common';
import { Component, HostListener } from '@angular/core';
import { TranslateModule } from '@ngx-translate/core';
import { CardComponent } from '../card/card.component';
import { ConfirmDialogComponent } from '../confirm-dialog/confirm-dialog.component';

interface CompanyProfile {
  imageUrl?: string;
  name: string;
  cvrNumber: string;
  websiteUrl?: string;
  email?: string;
  phoneNumber?: string;
  address?: string;
  city?: string;
  country?: string;
  investmentStage: string;
  investmentPreference: string;
  investmentSize: string;
  companyIndustries?: Array<{ title: string }>;
  companyCategories?: Array<{ title: string }>;
  description?: string;
  id?: string;           // ← Added
  canEdit?: boolean;     // ← Added
}

interface CompanyWrapper {
  companyProfileData: CompanyProfile;
}

@Component({
  selector: 'app-company-card',
  standalone: true,
  imports: [TranslateModule, CardComponent, CommonModule, ConfirmDialogComponent],
  templateUrl: './company-card.component.html',
  styleUrl: './company-card.component.css',
})
export class CompanyCardComponent {
  /** Dummy data – replace with API */
  company: CompanyWrapper = {
    companyProfileData: {
      imageUrl: 'https://picsum.photos/seed/company1/200/200',
      name: 'Nordic Innovate A/S',
      cvrNumber: 'DK12345678',
      websiteUrl: 'https://nordic-innovate.example.com',
      email: 'contact@nordic-innovate.example.com',
      phoneNumber: '+45 12 34 56 78',
      address: 'Vesterbrogade 12',
      city: 'Copenhagen',
      country: 'DK',
      investmentStage: 'SEED',
      investmentPreference: 'EQUITY',
      investmentSize: 'MEDIUM',
      companyIndustries: [
        { title: 'FinTech' },
        { title: 'SaaS' },
        { title: 'AI & Machine Learning' },
        { title: 'HealthTech' },
        { title: 'EdTech' },
      ],
      companyCategories: [
        { title: 'Seed & Venture' },
        { title: 'Corporate' },
        { title: 'AI & Machine Learning' },
        { title: 'HealthTech' },
        { title: 'EdTech' },
      ],
      description:
        'Nordic Innovate is a Copenhagen-based fintech startup that leverages AI to streamline cross-border payments for SMEs. Founded in 2022, we are currently raising a €3 M seed round. Our platform reduces transaction costs by up to 70% and supports 50+ currencies with real-time compliance checks. Backed by top Nordic VCs.',
      id: 'company-123',      // ← Added
      canEdit: true,          // ← Added
    },
  };

  // === Expansion States ===
  isCategoriesExpanded = false;
  isIndustriesExpanded = false;
  isDescriptionExpanded = false;
  private isMouseInside = false;

  // === Dropdown & Dialog ===
  activeDropdown: string | null = null;
  showConfirmDialog = false;
  selectedCompanyId: string | null = null;

  // === CATEGORIES ===
  get categories() {
    return this.company.companyProfileData.companyCategories ?? [];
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
    return this.company.companyProfileData.companyIndustries ?? [];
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
    return this.company.companyProfileData.description ?? '';
  }
  get hasDescription() {
    return this.description.trim().length > 0;
  }
  get isLongDescription() {
    return this.description.length > 100;
  }
  get shouldShowReadMore() {
    return this.hasDescription && this.isLongDescription && !this.isDescriptionExpanded;
  }
  get displayedDescription() {
    if (!this.hasDescription) return '';
    if (!this.isLongDescription || this.isDescriptionExpanded) return this.description;
    return this.description.substring(0, 150) + '...';
  }
  expandDescription() {
    this.isDescriptionExpanded = true;
  }

  // === DROPDOWN & DIALOG ===
  toggleDropdown(event: Event) {
    event.stopPropagation();
    const id = this.company.companyProfileData.id!;
    this.activeDropdown = this.activeDropdown === id ? null : id;
  }

  openLeaveConfirmation(event: Event) {
    event.preventDefault();
    this.selectedCompanyId = this.company.companyProfileData.id!;
    this.showConfirmDialog = true;
    this.activeDropdown = null;
  }

  handleLeaveConfirm() {
    console.log('Leave confirmed for company:', this.selectedCompanyId);
    // TODO: Call API to leave company
    this.showConfirmDialog = false;
    this.selectedCompanyId = null;
  }

  handleDialogCancel() {
    this.showConfirmDialog = false;
    this.selectedCompanyId = null;
  }

  // Close dropdown on outside click
  @HostListener('document:click')
  onDocumentClick() {
    this.activeDropdown = null;
  }

  // === MOUSE LEAVE: Collapse all ===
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
      }
    }, 150);
  }

  // === COUNTRY NAME ===
  getCountryName(isoCode: string): string {
    const map: Record<string, string> = {
      DK: 'Denmark',
      SE: 'Sweden',
      NO: 'Norway',
      FI: 'Finland',
      US: 'United States',
      GB: 'United Kingdom',
      DE: 'Germany',
    };
    return map[isoCode.toUpperCase()] ?? isoCode;
  }
}