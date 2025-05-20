// navigation.service.ts
import { Injectable } from '@angular/core';
import { Event, NavigationEnd, Router } from '@angular/router';
import { filter } from 'rxjs/operators';

@Injectable({ providedIn: 'root' })
export class NavigationService {
  private _previousUrl: string | null = null;
  private _currentUrl: string | null = null;

  constructor(private router: Router) {
    this._currentUrl = this.router.url;
    // Inside the constructor
    this.router.events
      .pipe(filter((event: Event): event is NavigationEnd => event instanceof NavigationEnd))
      .subscribe(event => {
        this._previousUrl = this._currentUrl;
        this._currentUrl = event.urlAfterRedirects;
      });
  }

  public get previousUrl(): string | null {
    return this._previousUrl;
  }

  public get currentUrl(): string | null {
    return this._currentUrl;
  }
}
