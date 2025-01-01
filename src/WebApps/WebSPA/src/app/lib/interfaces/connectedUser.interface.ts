export interface ConnectedUserNetworkResponse {
    data: ConnectedUser[];
    totalRecords: number;
    pageSize: number;
    pageNumber: number;
  }
  export type OnlineStatus =
  | 'Online'
  | 'Away'
  | 'Offline'

  export interface ConnectedUser {
    id: string;
    email: string;
    name: string | null;
    imageUrl: string | null;
    lastMessage: string | null;
    status: OnlineStatus;
    isActive: boolean;
    createdOn: string;
    lastConversationTime: string | null;
  }

 