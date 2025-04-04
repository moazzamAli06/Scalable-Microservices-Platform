import { FieldsVisibility } from '@lib/enums/fields-visibility.enum';
import { NetworkItem, UserProfile } from '@lib/interfaces';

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

function shouldShowImage(user: NetworkItem | UserProfile, isPublicProfile: boolean = false): boolean {
  if (isPublicProfile) {
    if (user.profileImageVisibility === FieldsVisibility.OnlyMe) {
      return false;
    } else {
      if (user.profileImageVisibility === FieldsVisibility.OnlyConnects && user.status !== 1) {
        return false;
      } else {
        return true;
      }
    }
  } else {
    return true;
  }
}

export const common = {
  shouldShowImage,
  shouldShowEmail,
  shouldShowPhoneNumber,
};
