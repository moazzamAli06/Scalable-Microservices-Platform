import { UserProfile } from '@lib/interfaces';
import { jwtDecode } from 'jwt-decode';
import { StorageObjectData, StorageObjectType } from './storage.types';

type StorageOptions = {
  api?: 'LocalStorage' | 'SessionStorage';
};

function getStorageApi(api: StorageOptions['api']): Storage {
  return api === 'SessionStorage' ? sessionStorage : localStorage;
}

function getItem<T extends StorageObjectType>(item: T, options?: StorageOptions): StorageObjectData<T>['data'] | null {
  // For appSession, check both localStorage and sessionStorage to support "Remember Me"
  if (item === 'appSession' && !options?.api) {
    // First check localStorage (for "Remember Me" sessions)
    const localData = localStorage.getItem(item.toString());
    if (localData) {
      return JSON.parse(localData) as StorageObjectData<T>['data'];
    }
    // Then check sessionStorage (for regular sessions)
    const sessionData = sessionStorage.getItem(item.toString());
    if (sessionData) {
      return JSON.parse(sessionData) as StorageObjectData<T>['data'];
    }
    return null;
  }
  
  const api = getStorageApi(options?.api || 'LocalStorage');
  const data = api.getItem(item.toString());
  return data ? (JSON.parse(data) as StorageObjectData<T>['data']) : null;
}

function setItem<T extends StorageObjectType>(
  itemName: T,
  data: StorageObjectData<T>['data'],
  options?: StorageOptions,
): void {
  if (data === null || data === undefined) {
    return;
  }

  const api = getStorageApi(options?.api || 'LocalStorage');
  api.setItem(itemName, JSON.stringify(data));
}

function removeItem<T extends StorageObjectType>(item: T, options?: StorageOptions): void {
  // For appSession, remove from both localStorage and sessionStorage
  if (item === 'appSession' && !options?.api) {
    localStorage.removeItem(item);
    sessionStorage.removeItem(item);
    return;
  }
  
  const api = getStorageApi(options?.api || 'LocalStorage');
  api.removeItem(item);
}

function clear(options?: StorageOptions): void {
  const api = getStorageApi(options?.api || 'LocalStorage');
  api.clear();
}

function decodeToken(token: string): any {
  try {
    if (!token) {
      return null;
    }
    return jwtDecode(token);
  } catch (error) {
    console.error('Invalid token:', error);
    return null;
  }
}

// TODO: BE has to remove this long key string from the token and send only the sid, name, email, etc.
function getSessionId(): string {
  const decodedToken = decodeToken(storage.getItem('appSession')?.accessToken as string);
  return decodedToken['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/sid'];
}

function getUserId(): string {
  const decodedToken = decodeToken(storage.getItem('appSession')?.accessToken as string);
  return decodedToken['sub'];
}

function getUserName(): string {
  const decodedToken = decodeToken(storage.getItem('appSession')?.accessToken as string);
  return decodedToken['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'];
}

function getUserEmail(): string {
  const decodedToken = decodeToken(storage.getItem('appSession')?.accessToken as string);
  return decodedToken['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress'];
}
function getUserRole(): string {
  const decodedToken = decodeToken(storage.getItem('appSession')?.accessToken as string);
  return decodedToken['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'];
}

function getUserInfo(): UserProfile {
  return storage.getItem('userInfo') as UserProfile;
}

export const storage = {
  getItem,
  setItem,
  removeItem,
  clear,
  decodeToken,
  getSessionId,
  getUserId,
  getUserName,
  getUserEmail,
  getUserInfo,
  getUserRole,
};
