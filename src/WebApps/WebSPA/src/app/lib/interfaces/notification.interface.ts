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
  createdOn: Date;
  createdBy: string;
  modifiedOn: Date;
  modifiedBy: string;
  isRead: boolean;
  isDeleted: boolean;
}