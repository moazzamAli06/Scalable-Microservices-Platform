export interface CompanyIndustry {
    companyId: string;
    industryId: string;
    companyServices: CompanyService[];
  }
  
  export interface CompanyService {
    companyId: string;
    serviceId: string;
  }
  
  export interface Company {
    id: string;
    userId: string;
    name: string;
    imageUrl: string | null;
    position: number;
    address: string;
    zipcode: string;
    city: string;
    country: string;
    websiteUrl: string;
    isActive: boolean;
    companyType: number;
    companyIndustries: CompanyIndustry[];
  }
  