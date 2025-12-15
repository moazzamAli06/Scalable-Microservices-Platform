// session-sync.service.ts
import { Injectable, NgZone, OnDestroy } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '@lib/services';
import { SignalrService } from '@lib/services/hubs/signalr.service';
import { storage } from '@lib/utils';
import { debounceTime, Subject } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class SessionSyncService implements OnDestroy {
  private channel: BroadcastChannel | null = null;
  private destroy$ = new Subject<void>();
  // private messageSubject = new Subject<MessageEvent>();

  constructor(
    private authService: AuthService,
    private signalrService: SignalrService,
    private router: Router,
    private zone: NgZone,
  ) {
    /*     this.messageSubject.pipe(debounceTime(100)).subscribe(event => this.handleMessage(event));
    this.channel.onmessage = event => this.messageSubject.next(event); */
    if (typeof BroadcastChannel !== 'undefined') {
      this.channel = new BroadcastChannel('session-channel');
      this.channel.onmessage = this.handleMessage.bind(this);
    } else {
      // Fallback to localStorage for older browsers
      window.addEventListener('storage', this.handleStorageChange.bind(this));
    }
  }

  // Broadcast logout event
  broadcastLogout(returnUrl?: string) {
    if (this.channel) {
      this.channel.postMessage({ type: 'LOGOUT', returnUrl });
    } else {
      // Use localStorage as fallback
      localStorage.setItem('session-event', JSON.stringify({ type: 'LOGOUT', returnUrl }));
      localStorage.removeItem('session-event');
    }
  }

  // Broadcast login event
  broadcastLogin(returnUrl?: string) {
    if (this.channel) {
      this.channel.postMessage({ type: 'LOGIN', returnUrl });
    } else {
      localStorage.setItem('session-event', JSON.stringify({ type: 'LOGIN', returnUrl }));
      localStorage.removeItem('session-event');
    }
  }

  private handleMessage(event: MessageEvent) {
    const { type, returnUrl } = event.data;
    this.handleEvent(type, returnUrl);
  }

  private handleStorageChange(event: StorageEvent) {
    if (event.key === 'session-event' && event.newValue) {
      const { type, returnUrl } = JSON.parse(event.newValue);
      this.handleEvent(type, returnUrl);
    }
  }

  private handleEvent(type: string, returnUrl?: string) {
    this.zone.run(() => {
      if (type === 'LOGOUT') {
        // Ensure all tabs cleanly stop SignalR and mark user as logged out
        this.authService.isAuthenticated$.next(false);
        this.signalrService.stopNetworkConnection();
        this.signalrService.stopNotificationConnection();
        window.location.reload();
      } else if (type === 'LOGIN') {
        // this.authService.isAuthenticated$.next(true);
        // this.signalrService.startNetworkConnection();
        // this.signalrService.startNotificationConnection();
        // this.router.navigate(['/']);
        window.location.reload();
      }
    });
  }

  ngOnDestroy() {
    this.destroy$.next();
    this.destroy$.complete();
    if (this.channel) {
      this.channel.close();
    }
  }
}
