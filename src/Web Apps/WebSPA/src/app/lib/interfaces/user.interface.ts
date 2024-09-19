export interface User {
  name: string;
  email: string;
  password: string;
  plan: PlanType;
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
