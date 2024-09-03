export interface Interest {
  id: number;
  title: string;
  image: string;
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
