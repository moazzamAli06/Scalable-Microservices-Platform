import { FieldsVisibility } from '@lib/enums/fields-visibility.enum';
import { NetworkItem, UserProfile, AssociatedUser } from '@lib/interfaces';

function shouldShowPhoneNumber(user: NetworkItem | UserProfile, isPublicProfile: boolean = false): boolean {
  if (isPublicProfile) {
    if (user.phoneNumberVisibility === FieldsVisibility.OnlyMe) {
      return false;
    } else {
      if (user.phoneNumberVisibility === FieldsVisibility.OnlyConnects && user.status !== 1) {
        return false;
      } else {
        return true;
      }
    }
  } else {
    return true;
  }
}

function shouldShowEmail(user: NetworkItem | UserProfile, isPublicProfile: boolean = false): boolean {
  if (isPublicProfile) {
    if (user.emailVisibility === FieldsVisibility.OnlyMe) {
      return false;
    } else {
      if (user.emailVisibility === FieldsVisibility.OnlyConnects && user.status !== 1) {
        return false;
      } else {
        return true;
      }
    }
  } else {
    return true;
  }
}

function shouldShowImage(
  user: NetworkItem | UserProfile | AssociatedUser,
  isPublicProfile: boolean = false,
  isConnectedUser: boolean = false,
): boolean {
  if (isPublicProfile) {
    if (user.profileImageVisibility === FieldsVisibility.OnlyMe) {
      return false;
    } else {
      if (user.profileImageVisibility === FieldsVisibility.OnlyConnects && user.status !== 1 && !isConnectedUser) {
        return false;
      } else {
        return true;
      }
    }
  } else {
    return true;
  }
}

function getAvatarUrl(nameOrEmail?: string): string {
  const encoded = encodeURIComponent(nameOrEmail || 'User');
  // return `https://api.dicebear.com/7.x/initials/svg?seed=${encoded}`;
  return `https://ui-avatars.com/api/?name=${encoded}&background=f7f7f7&color=204c93`;
}

export const common = {
  shouldShowImage,
  shouldShowEmail,
  shouldShowPhoneNumber,
  getAvatarUrl,
};
