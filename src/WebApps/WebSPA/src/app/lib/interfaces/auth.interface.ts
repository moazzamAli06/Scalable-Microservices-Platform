export interface Interest {
  id: string;
  title: string;
  imageUrl: string | null;
}

export interface UserInterest {
  userId: string;
  interestId: string;
}

export interface UserInterestResponse {
  message: string;
  success: boolean;
  data: UserInterest[];
}
export interface AuthResponse {
  succeeded: boolean;
  message: string;
  statusCode: number;
  errors: string[] | null;
  data: {
    accessToken: string;
    refreshToken: string;
  };
}

export interface Login {
  email: string;
  password: string;
}

export interface ForgotPassword {
  email: string;
}
export interface InterestResponse {
  pageNumber: number;
  pageSize: number;
  totalRecords: number;
  data: Interest[];
}

export interface ForgetPasswordResponse {
  succeeded: boolean;
  message: string;
  statusCode: number;
  errors: string[] | null;
}

export interface Service {
  id: string;
  industoryId: string;
  title: string;
}

export interface Industory {
  id: string;
  title: string;
  imageUrl: string | null;
  services: Service[];
}

export interface IndustoryResponse {
  pageNumber: number;
  pageSize: number;
  totalRecords: number;
  data: Industory[];
}

export interface Company {
  name: string;
  address: string;
  zipcode: string;
  city: string;
  country: string;
  websiteUrl: string;
  companyIndustries: [{ industoryId: string; CompanyServices: [{ serviceId: string }] }];
}

export interface CompanyResponse {
  message: string;
  success: boolean;
  data: Company;
}
