export interface Filter {
  type: string;
  values: string[];
}

export interface NetworkPayload {
  userId: string;
  query: string;
  pageNumber: number;
  pageSize: number;
  orderType?: number | null;
  searchType?: number | null;
}

export interface InvitePayload {
  senderId: string;
  receiverId: string;
  isAccepted: boolean | false;
}

export interface Invite {
  senderId: string;
  receiverId: string;
  requestDate: Date | null;
  isAccepted: boolean | false;
}

export interface NetworkResponse {
  data: NetworkItem[];
  totalRecords: number;
  pageSize: number;
  pageNumber: number;
}

export interface NetworkItem {
  id: string;
  email: string;
  name: string | null;
  headline: string | null;
  phoneNumber: string | null;
  businessCompanyName: string;
  businessCompanyPosition: string;
  linkedInUrl: string | null;
  facebookUrl: string | null;
  instaUrl: string | null;
  twitterUrl: string | null;
  imageUrl: string | null;
  subscriptionType: number | null;
  profileImageVisibility: number;
  emailVisibility: number;
  phoneNumberVisibility: number;
  userInterestVisibility: number;
  isBusinessPartner: boolean;
  advisorId: string | null;
  businessCompanyId: string | null;
  holdingCompanyId: string | null;
  isActive: boolean;
  createdOn: string;
  modifiedOn: string | null;
  bio: string | null;
  status: number | null;
  lastConversationTime: string | null;
  lastMessageSenderId: string;
  unreadMessageCount: number;
  lastMessage: string | null;
}
