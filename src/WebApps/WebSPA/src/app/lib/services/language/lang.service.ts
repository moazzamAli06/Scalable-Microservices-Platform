import { DOCUMENT } from '@angular/common';
import { Injectable, OnDestroy, inject } from '@angular/core';
import { storage } from '@lib/utils';
import { BehaviorSubject, Subject, fromEventPattern } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
import { AppLang } from './lang.config';
import { TranslateService } from '@ngx-translate/core';

@Injectable({
  providedIn: 'root',
})
export class LangService implements OnDestroy {
  constructor(private readonly _translateService: TranslateService) {

  }
  currentLang$ = new BehaviorSubject<AppLang | null>(this._storedLang);

  private readonly _document = inject(DOCUMENT);

  private readonly _destroy$ = new Subject();


  public get currentLang(): AppLang | null {
    return this.currentLang$.getValue();
  }

  private get _storedLang(): AppLang | null {
    return storage.getItem('appLang') as AppLang | null;
  }

  private set _storedLang(lang: AppLang | null) {
    storage.setItem('appLang', lang as AppLang);
  }

  ngOnDestroy(): void {
    this._destroy$.complete();
    this._destroy$.unsubscribe();
  }

  init(): void {
    this.setLang(this._storedLang || 'en');
  }

  /**
   * Manually changes language in LocalStorage & HTML body
   *
   * @param lang new language
   */
  setLang(lang: AppLang): void {
    this._clearLangs();
    this._storedLang = lang;

    this.currentLang$.next(lang);
    this._translateService.use(lang);
  }

  /**
   * Clears all languages in AppLang enum from the HTML element
   *
   */
  private _clearLangs(): void {
    this._document.body.classList.remove('system', 'da', 'en');
  }
}
