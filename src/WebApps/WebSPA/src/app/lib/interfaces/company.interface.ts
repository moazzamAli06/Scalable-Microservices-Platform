export interface CompanyIndustry {
  companyId: string;
  title: string;
  industryId: string;
  companyServices: CompanyServiceModel[];
}

export interface CompanyCategory{
  companyId : string;
  categoryId: string;
  title: string;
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
  companyCategories: CompanyCategory[];
  investmentStage: number; // Enum as string
  investmentSize: number;   // Enum as string
  investmentPreference: number; // Enum as string
  description: string;
  isCompanyAlreadyExist: boolean;
  isCompanyAlreadyClaimedByUser: boolean;
  associatedUsers: AssociatedUser[];
}

export interface AssociatedUser {
  associatedUserType: number;
  companyId: string;
  createdBy: string;
  createdOn: string;
  profileImageVisibility:boolean;
  status:boolean;
  email: string;
  id: string;
  imageUrl: string;
  isDeleted: boolean;
  modifiedBy: string | null;
  modifiedOn: string | null;
  name: string;
  position: string | null;
  userId: string;
}
