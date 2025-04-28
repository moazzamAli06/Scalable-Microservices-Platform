export interface MessageResponse {
  data: Message[];
  totalRecords: number;
  pageSize: number;
  pageNumber: number;
}

export interface NetworkChatPayload {
  userId: string;
  connectedUserId: string;
  pageNumber: number;
  pageSize: number;
}

export interface MessagePayload {
  senderId: string; // e.g., user ID or name
  receiverId: string;
  messageText: string;
  createdAt: Date;
  isRead: boolean;
}

export interface Message {
  id: string;
  senderId: string; // e.g., user ID or name
  receiverId: string;
  messageText: string;
  createdAt: Date;
  isRead: boolean;
}

export interface MessageGroup {
  date: string;
  label: string;
  messages: Message[];
}
