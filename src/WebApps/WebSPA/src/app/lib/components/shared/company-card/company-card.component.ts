import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { TranslateModule } from '@ngx-translate/core';
import { CardComponent } from '../card/card.component';

/**
 * Dummy data model – reflects the shape expected by the template
 */
interface CompanyProfile {
  imageUrl?: string;
  name: string;
  cvrNumber: string;
  websiteUrl?: string;
  email?: string;
  phoneNumber?: string;
  address?: string;
  city?: string;
  country?: string;               // ISO-2 code, e.g. "DK"
  investmentStage: string;        // raw value, will be piped with | investmentStage
  investmentPreference: string;   // raw value, will be piped with | investmentPreference
  investmentSize: string;         // raw value, will be piped with | investmentSize
  companyIndustries?: Array<{ title: string }>;
  description?: string;
}

interface CompanyWrapper {
  companyProfileData: CompanyProfile;
}

@Component({
  selector: 'app-company-card',
  standalone: true,
  imports: [TranslateModule, CardComponent, CommonModule ],
  templateUrl: './company-card.component.html',
  styleUrl: './company-card.component.css',
})
export class CompanyCardComponent {
  /** Dummy company – replace with real API call when ready */
  company: CompanyWrapper = {
    companyProfileData: {
      imageUrl: 'https://picsum.photos/seed/company1/200/200', // placeholder image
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
      ],
      description:
        'Nordic Innovate is a Copenhagen-based fintech startup that leverages AI to streamline cross-border payments for SMEs. Founded in 2022, we are currently raising a €3 M seed round.',
    },
  };

  /**
   * Helper used in the template to turn a country ISO-2 code into a human-readable name.
   * In a real app this would come from a translation file or a service.
   */
  getCountryName(isoCode: string): string {
    const map: Record<string, string> = {
      DK: 'Denmark',
      SE: 'Sweden',
      NO: 'Norway',
      FI: 'Finland',
      US: 'United States',
      GB: 'United Kingdom',
      DE: 'Germany',
      // …add more as needed
    };
    return map[isoCode.toUpperCase()] ?? isoCode;
  }
}