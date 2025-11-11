import { Pipe, PipeTransform } from '@angular/core';
import { AssociatedUserType } from '@lib/enums/associated-user-type.enum';
import { InvestmentPreference } from '@lib/enums/investment-preference.enum';
import { InvestmentSize } from '@lib/enums/investment-size.enum';
import { InvestmentStage } from '@lib/enums/investment-stage.enum';

@Pipe({
  name: 'associatedUserType',
  standalone: true // Add this flag
})
export class AssociatedUserTypePipe implements PipeTransform {
  transform(value: AssociatedUserType): string {
    switch (value) {
      case AssociatedUserType.SuperAdmin:
        return 'Super Administrator';
      case AssociatedUserType.Admin:
        return 'Administrator';
      case AssociatedUserType.Member:
        return 'Team Member';
      case AssociatedUserType.Contributor:
        return 'Contributor';
      case AssociatedUserType.Pending:
        return 'Pending Invitation';
      default:
        return 'undisclosed';
    }
  }
}


@Pipe({
  name: 'investmentStage',
  standalone: true
})
export class InvestmentStagePipe implements PipeTransform {
  transform(value: InvestmentStage): string {
    switch (value) {
      case InvestmentStage.Early:
        return 'Early Stage';
      case InvestmentStage.Late:
        return 'Late Stage';
      case InvestmentStage.Turnaround:
        return 'Turnaround';
      default:
        return 'undisclosed';
    }
  }
}

@Pipe({
  name: 'investmentSize',
  standalone: true
})
export class InvestmentSizePipe implements PipeTransform {
  transform(value: InvestmentSize): string {
    switch (value) {
      case InvestmentSize.Upto_250k:
        return 'Up to $250K';
      case InvestmentSize.Above_1M:
        return 'Above $1M';
      case InvestmentSize.Below_1M:
        return 'Below $1M';
      default:
        return 'undisclosed';
    }
  }
}

@Pipe({
  name: 'investmentPreference',
  standalone: true
})
export class InvestmentPreferencePipe implements PipeTransform {
  transform(value: InvestmentPreference): string {
    switch (value) {
      case InvestmentPreference.Venture_capital_cases:
        return 'Venture Capital';
      case InvestmentPreference.Traditional_cases:
        return 'Traditional';
      default:
        return 'undisclosed';
    }
  }
}