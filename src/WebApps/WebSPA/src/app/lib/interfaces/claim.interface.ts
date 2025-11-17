import { Company } from "./company.interface";
import { UserProfile } from "./user.interface";

export interface ClaimData {
    userInfo: UserProfile;
    companyInfo: Company;
    status: claimStatus;
    createdOn: string;
}
export enum claimStatus {
  PENDING = 0,
  ACCEPTED = 1,
  REJECTED = 2,
}

export interface ClaimRequestResponse {
  pageNumber: number;
  pageSize: number;
  totalRecords: number;
  data: ClaimData[];
}