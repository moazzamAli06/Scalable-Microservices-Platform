import { Interest, UserInterest } from './auth.interface';
import { Company, CompanyResponse } from './company.interface';
import { NetworkItem } from '@lib/interfaces';

export interface User {
  name: string;
  email: string;
  password: string;
  plan: PlanType;
}

export interface UserProfile {
  id: string;
  email: string;
  name: string;
  headline: string | null;
  phoneNumber: string | null;
  linkedInUrl: string | null;
  facebookUrl: string | null;
  instaUrl: string | null;
  twitterUrl: string | null;
  imageUrl: string | null;
  profileImageVisibility: number;
  emailVisibility: number;
  phoneNumberVisibility: number;
  userInterestVisibility: number;
  isBusinessPartner: boolean;
  advisorId: string | null;
  isActive: boolean;
  businessCompanyId?: string;
  businessCompanyPosition?: string;
  holdingCompanyId?: string;
  createdOn: string;
  modifiedOn: string;
  bio: string | null;
  status: number | null;
}
export interface UserProfileData {
  userInfo: UserProfile;
  userInterests: UserInterest[];
  interests: Interest[];
  businessCompanies?: CompanyResponse; // Replace `any` with the actual interface if available
  holdingCompany?: Company; // Replace `any` with the actual interface if available
}
export interface UserProfileResponse {
  message: string;
  success: boolean;
  data: UserProfileData;
}
export type PlanType =
  | 'BusinessPartner'
  | 'Promentum'
  | 'Entrepreneur-free'
  | 'Entrepreneur-Essential'
  | 'Entrepreneur-Advanced'
  | 'Entrepreneur-Extensive'
  | 'Investor'
  | 'Advisor';
