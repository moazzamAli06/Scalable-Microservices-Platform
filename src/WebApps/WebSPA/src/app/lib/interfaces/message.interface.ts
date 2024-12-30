export interface Message {
    sender: string; // e.g., user ID or name
    content: string;
    timestamp: Date;
  }

  export interface NetworkUser {
    id: string;
    name: string;
    imageUrl: string | null;
    lastMessage: string;
    messages: Message[];
  }