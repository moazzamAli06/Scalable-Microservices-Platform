export interface User {
  name: string;
  email: string;
  password: string;
  plan: PlanType;
}

export interface UserProfile {
  name: string;
  position: string;
  email: string;
  phoneNumber: string;
  socialMediaUrl: string;
  bio: string;
}

export interface UserProfileResponse {
  message: string;
  success: boolean;
  data: UserProfile;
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
