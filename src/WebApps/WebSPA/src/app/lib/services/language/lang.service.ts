import { DOCUMENT } from '@angular/common';
import { Injectable, OnDestroy, inject } from '@angular/core';
import { storage } from '@lib/utils';
import { BehaviorSubject, Subject, fromEventPattern } from 'rxjs';
import { takeUntil } from 'rxjs/operators';
import { AppLang } from './lang.config';

@Injectable({
  providedIn: 'root',
})
export class LangService implements OnDestroy {
  currentLang$ = new BehaviorSubject<AppLang | null>(this._storedLang);

  private readonly _document = inject(DOCUMENT);

  private readonly _destroy$ = new Subject();

  private readonly _mediaQuery = window.matchMedia('(prefers-color-scheme: light)');

  public get currentLang(): AppLang | null {
    return this.currentLang$.getValue();
  }

  public get systemLang(): AppLang {
    return this._mediaQuery.matches ? 'da' : 'en';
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

    let bodyClass = lang;
    this.currentLang$.next(bodyClass);

    if (lang === 'en') {
      bodyClass = this.systemLang;
    }
    this._document.body.classList.add(bodyClass);
  }

  /**
   * Handles system theme changes & applies theme automatically
   *
   */
  private _listenForMediaQueryChanges(): void {
    fromEventPattern<MediaQueryListEvent>(
      this._mediaQuery.addListener.bind(this._mediaQuery),
      this._mediaQuery.removeListener.bind(this._mediaQuery)
    )
      .pipe(takeUntil(this._destroy$))
      .subscribe(() => {
        // Only applies changes when the current language is "en"
        if (this._storedLang === 'en') {
          this.setLang('en');
        }
      });
  }

  /**
   * Clears all languages in AppLang enum from the HTML element
   *
   */
  private _clearLangs(): void {
    this._document.body.classList.remove('system', 'da', 'en');
  }
}
