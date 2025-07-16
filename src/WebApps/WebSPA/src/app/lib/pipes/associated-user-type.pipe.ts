import { Pipe, PipeTransform } from '@angular/core';
import { AssociatedUserType } from '@lib/enums/associated-user-type.enum';

@Pipe({
  name: 'associatedUserType',
  standalone: true // Add this flag
})
export class AssociatedUserTypePipe implements PipeTransform {
  transform(value: AssociatedUserType): string {
    switch (value) {
      case AssociatedUserType.Admin:
        return 'Administrator';
      case AssociatedUserType.Member:
        return 'Team Member';
      case AssociatedUserType.Contributor:
        return 'Contributor';
      default:
        return 'Unknown';
    }
  }
}