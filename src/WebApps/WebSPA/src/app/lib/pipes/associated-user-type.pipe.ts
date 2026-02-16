import { Pipe, PipeTransform } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { AssociatedUserType } from '@lib/enums/associated-user-type.enum';
import { InvestmentPreference } from '@lib/enums/investment-preference.enum';
import { InvestmentSize } from '@lib/enums/investment-size.enum';
import { InvestmentStage } from '@lib/enums/investment-stage.enum';

@Pipe({
  name: 'associatedUserType',
  standalone: true,
  pure: false // Re-run when language changes
})
export class AssociatedUserTypePipe implements PipeTransform {
  constructor(private translate: TranslateService) {}

  transform(value: AssociatedUserType | null | undefined): string {
    if (value == null) return this.translate.instant('pipes.undisclosed');
    const key = this.getTranslationKey(value);
    return this.translate.instant(key);
  }

  private getTranslationKey(value: AssociatedUserType): string {
    switch (value) {
      case AssociatedUserType.SuperAdmin:
        return 'pipes.associatedUserType.superAdmin';
      case AssociatedUserType.Admin:
        return 'setting.account.manage.admin';
      case AssociatedUserType.Member:
        return 'setting.account.manage.member';
      case AssociatedUserType.Contributor:
        return 'setting.account.manage.contributor';
      case AssociatedUserType.Pending:
        return 'profile.network.invited';
      default:
        return 'pipes.undisclosed';
    }
  }
}

@Pipe({
  name: 'investmentStage',
  standalone: true,
  pure: false
})
export class InvestmentStagePipe implements PipeTransform {
  constructor(private translate: TranslateService) {}

  transform(value: InvestmentStage | null | undefined): string {
    if (value == null) return this.translate.instant('pipes.undisclosed');
    const key = this.getTranslationKey(value);
    return this.translate.instant(key);
  }

  private getTranslationKey(value: InvestmentStage): string {
    switch (value) {
      case InvestmentStage.Early:
        return 'filter.early';
      case InvestmentStage.Late:
        return 'filter.late';
      case InvestmentStage.Turnaround:
        return 'filter.turnaround';
      default:
        return 'pipes.undisclosed';
    }
  }
}

@Pipe({
  name: 'investmentSize',
  standalone: true,
  pure: false
})
export class InvestmentSizePipe implements PipeTransform {
  constructor(private translate: TranslateService) {}

  transform(value: InvestmentSize | null | undefined): string {
    if (value == null) return this.translate.instant('pipes.undisclosed');
    const key = this.getTranslationKey(value);
    return this.translate.instant(key);
  }

  private getTranslationKey(value: InvestmentSize): string {
    switch (value) {
      case InvestmentSize.Upto_250k:
        return 'profile.businessForm.upTo250k';
      case InvestmentSize.Upto_1M:
        return 'profile.businessForm.upTo1M';
      case InvestmentSize.Above_1M:
        return 'profile.businessForm.above1M';
      default:
        return 'pipes.undisclosed';
    }
  }
}

@Pipe({
  name: 'investmentPreference',
  standalone: true,
  pure: false
})
export class InvestmentPreferencePipe implements PipeTransform {
  constructor(private translate: TranslateService) {}

  transform(value: InvestmentPreference | null | undefined): string {
    if (value == null) return this.translate.instant('pipes.undisclosed');
    const key = this.getTranslationKey(value);
    return this.translate.instant(key);
  }

  private getTranslationKey(value: InvestmentPreference): string {
    switch (value) {
      case InvestmentPreference.Venture_capital_cases:
        return 'filter.ventureCapital';
      case InvestmentPreference.Traditional_cases:
        return 'filter.traditional';
      default:
        return 'pipes.undisclosed';
    }
  }
}