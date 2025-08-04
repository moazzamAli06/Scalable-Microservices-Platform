import { UserProfile } from '@lib/interfaces';
import { AppLang } from '@lib/services/language/lang.config';
import { AppTheme } from '@lib/services/theme';

type StorageObjectMap = {
  appSession: {
    accessToken: string;
    refreshToken: string;
  };
  appTheme: AppTheme;
  userInfo: UserProfile;
  rememberUser: string;
  appLang: AppLang;
};

export type StorageObjectType = 'appSession' | 'appTheme' | 'userInfo' | 'rememberUser' | 'appLang';

export type StorageObjectData<T extends StorageObjectType> = {
  type: T;
  data: StorageObjectMap[T];
};
