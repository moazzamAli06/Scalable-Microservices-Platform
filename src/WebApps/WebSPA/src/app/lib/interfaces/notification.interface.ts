export interface NotificationResponse {
    data: Notification[];
    totalRecords: number;
    pageSize: number;
    pageNumber: number;
  }

export interface NotificationPayload {
  userId: string; // e.g., user ID or name
  pageNumber: number;
  pageSize: number;
}

export interface Notification {
  id: string;
  senderId: string; // e.g., user ID or name
  receiverId: string;
  title: string;
  senderName: string;
  senderProfileImageUrl: string;
  details: string;
  type: number;
  relatedEntityId?: string;
  createdOn: Date;
  createdBy: string;
  modifiedOn: Date;
  modifiedBy: string;
  isRead: boolean;
  isDeleted: boolean;
}

export enum NotificationType {
  WelcomeGreetings = 0,
  InviteToConnect = 1,
  InviteAccepted = 2,
  MessageReceived = 3,
  AdvisorAssigned = 4,
  AdvisorRevoked = 5,
  ResourceRecommendation = 6,
  Recommendation = 7,
  CompanyJoinRequested = 8,
  CompanyJoinAccepted = 9,
  CompanyClaimAccepted = 10
}