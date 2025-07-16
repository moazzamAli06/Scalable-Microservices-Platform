export interface CompanyIndustry {
  companyId: string;
  title: string;
  industryId: string;
  companyServices: CompanyServiceModel[];
}

export interface CompanyServiceModel {
  title: string;
  companyId: string;
  serviceId: string;
}

export interface Company {
  id: string;
  userId: string;
  ownerId: string;
  name: string;
  email: string;
  imageUrl: string | null;
  position: number;
  address: string;
  cvrNumber: string;
  zipcode: string;
  phoneNumber: string;
  countryCode: string;
  city: string;
  country: string;
  websiteUrl: string;
  isActive: boolean;
  companyType: number;
  companyIndustries: CompanyIndustry[];
  description: string;
  isCompanyAlreadyExist: boolean;
  isCompanyAlreadyClaimedByUser: boolean;
}
