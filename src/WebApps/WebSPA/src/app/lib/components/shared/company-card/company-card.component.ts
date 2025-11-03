import { CommonModule } from '@angular/common';
import { Component, HostListener } from '@angular/core';
import { TranslateModule } from '@ngx-translate/core';
import { CardComponent } from '../card/card.component';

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
}

interface CompanyWrapper {
  companyProfileData: CompanyProfile;
}

@Component({
  selector: 'app-company-card',
  standalone: true,
  imports: [TranslateModule, CardComponent, CommonModule],
  templateUrl: './company-card.component.html',
  styleUrl: './company-card.component.css',
})
export class CompanyCardComponent {
  /** Dummy data */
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
        { title: 'EdTech & eLearning' },
        { title: 'FinTech & Blockchain' },
        { title: 'SaaS' },
        { title: 'AI & Machine Learning' },
        { title: 'HealthTech' },
        { title: 'EdTech & eLearning' },
      ],
      companyCategories: [
        { title: 'Seed & Venture' },
        { title: 'Seed & Venture' },
        { title: 'Corporate' },
        { title: 'Corporate' },
        { title: 'Corporate' },
        { title: 'AI & Machine Learning' },
        { title: 'AI & Machine Learning' },
        { title: 'AI & Machine Learning' },
      ],
       description:
         'Nordic Innovate is a Copenhagen-based fintech startup that leverages AI to streamline cross-border payments for SMEs. Founded in 2022, we are currently raising a €3 M seed round. Our platform reduces transaction costs by up to 70% and supports 50+ currencies with real-time compliance checks. Backed by top Nordic VCs.lorem ipsum dolor sit amet, consectetur adipiscing elit. Sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur. Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum.',
    },
  };

  // Expansion states
  isCategoriesExpanded = false;
  isIndustriesExpanded = false;
  isDescriptionExpanded = false;
  private isMouseInside = false;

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
  get shouldTruncateDescription() {
    return this.hasDescription && !this.isDescriptionExpanded;
  }
  expandDescription() {
    this.isDescriptionExpanded = true;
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
