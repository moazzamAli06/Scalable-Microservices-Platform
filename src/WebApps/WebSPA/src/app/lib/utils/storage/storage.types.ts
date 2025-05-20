import { UserProfile } from '@lib/interfaces';
import { AppTheme } from '@lib/services/theme';

type StorageObjectMap = {
  appSession: {
    accessToken: string;
    refreshToken: string;
  };
  appTheme: AppTheme;
  userInfo: UserProfile;
  rememberUser: string;
};

export type StorageObjectType = 'appSession' | 'appTheme' | 'userInfo' | 'rememberUser';

export type StorageObjectData<T extends StorageObjectType> = {
  type: T;
  data: StorageObjectMap[T];
};
