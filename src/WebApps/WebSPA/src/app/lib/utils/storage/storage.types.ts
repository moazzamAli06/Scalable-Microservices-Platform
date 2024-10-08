import { AppTheme } from '@lib/services/theme';

type StorageObjectMap = {
  appSession: {
    accessToken: string;
    refreshToken: string;
  };
  appTheme: AppTheme;
};

export type StorageObjectType = 'appSession' | 'appTheme';

export type StorageObjectData<T extends StorageObjectType> = {
  type: T;
  data: StorageObjectMap[T];
};
