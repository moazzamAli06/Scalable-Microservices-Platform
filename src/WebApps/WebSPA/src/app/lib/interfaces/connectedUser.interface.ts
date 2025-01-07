export interface ConnectedUserNetworkResponse {
    data: ConnectedUser[];
    totalRecords: number;
    pageSize: number;
    pageNumber: number;
  }
  
  export interface ConnectedUser {
    id: string;
    email: string;
    name: string | null;
    imageUrl: string | null;
    lastMessage: string | null;
    status: number | null;
    isActive: boolean;
    createdOn: string;
    lastConversationTime: string | null;
  }

 