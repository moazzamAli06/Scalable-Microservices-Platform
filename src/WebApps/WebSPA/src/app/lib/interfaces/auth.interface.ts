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
  detail?: string;
  data: {
    accessToken: string;
    refreshToken: string;
  };
}

export interface Login {
  email: string;
  password: string;
  rememberMe?: boolean;
}

export interface ForgotPassword {
  email: string;
}

export interface ResetPassword {
  code: string;
  email: string;
  newPassword: string;
}

export interface InterestResponse {
  pageNumber: number;
  success: boolean;
  message: string;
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
  industryId: string;
  title: string;
}

export interface Industry {
  id: string;
  title: string;
  imageUrl: string | null;
  services: Service[];
}

export interface IndustryResponse {
  pageNumber: number;
  pageSize: number;
  totalRecords: number;
  data: Industry[];
}

export interface RefreshTokenResponse {
  succeeded: boolean;
  data: { accessToken: string; refreshToken: string } | null;
  message: string;
  statusCode: number;
  errors: string[] | null;
}
