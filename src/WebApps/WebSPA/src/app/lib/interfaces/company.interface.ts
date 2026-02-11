import { InvestmentPreference } from '@lib/enums/investment-preference.enum';
import { InvestmentSize } from '@lib/enums/investment-size.enum';
import { InvestmentStage } from '@lib/enums/investment-stage.enum';
import { AssociatedUserType } from '@lib/enums/associated-user-type.enum';
import { UserProfile } from '@lib/interfaces/user.interface';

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

export interface CompanyResponse {
    data: Company[];
    totalRecords: number;
    pageSize: number;
    pageNumber: number;
  }

export interface Company {
  id: string;
  name: string;
  email: string;
  imageUrl: string | null;
  position: number;
  address: string;
  cvrNumber: string;
  // Indicates if this company was registered via CVR lookup (true) or manually (false)
  isCvrBasedRegistration?: boolean;
  zipcode: string;
  phoneNumber: string;
  countryCode: string;
  city: string;
  country: string;
  websiteUrl: string;
  isActive: boolean;
  isFavourite: boolean;
  isUserAssociated: boolean;
  companyType: number;
  companyIndustries: CompanyIndustry[];
  companyCategories: CompanyCategory[];
  investmentStage: number; // Enum as string
  investmentSize: number;   // Enum as string
  investmentPreference: number; // Enum as string
  description: string;
  isAdmin: boolean;
  isCompanyOpenToClaim: boolean;
  isAssociated: boolean;
  isCompanyAlreadyExist: boolean;
  isCompanyAlreadyClaimedByUser: boolean;
  isPendingJoinRequestByUser: boolean;
  associatedUsers: AssociatedUser[];
  canEdit: boolean; // Assuming UserProfile is defined elsewhere
}

export interface AssociatedUser {
  id?: string;
  associatedUserType: AssociatedUserType;
  isCompanyOwner?: boolean;
  companyId: string;
  createdBy?: string;
  createdOn?: string;
  profileImageVisibility?:boolean;
  status?:boolean;
  email?: string;
  imageUrl?: string;
  isDeleted?: boolean;
  isDefault?: boolean;
  modifiedBy?: string | null;
  modifiedOn?: string | null;
  name?: string;
  position?: string | null;
  userId: string;
}

export interface AssociatedUserResponse {
    data: AssociatedUser[];
    totalRecords: number;
    pageSize: number;
    pageNumber: number;
  }

export interface CompanyFilter {
  categoryIds?: string[];
  userId?: string;
  industryIds?: string[];
  investmentStage?: InvestmentStage | null;
  investmentSize?: InvestmentSize | null;
  investmentPreference?: InvestmentPreference | null;
  searchQuery?: string | null;
  pageNumber?: number;
  pageSize?: number;
  sortBy?: number | null;
  onlyFavourites?: boolean;
}

export interface ManageCompanyAssociatedUserFilter {
  currentUserId?: string;
  companyId?: string;
  searchQuery?: string | null;
  pageNumber?: number;
  pageSize?: number;
  sortBy?: number | null;
  userType?: number;
}