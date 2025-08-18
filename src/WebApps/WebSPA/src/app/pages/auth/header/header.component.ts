import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { environment } from '@env/environment';
import { SignalrService } from '@lib/services/hubs/signalr.service';
import { AppLang, LangService } from '@lib/services/language';
import { TranslateModule, TranslateService } from '@ngx-translate/core';
import { Subject } from 'rxjs';
import { takeUntil } from 'rxjs/operators';

@Component({
  selector: 'app-auth-header',
  standalone: true,
  imports: [CommonModule, TranslateModule],
  templateUrl: './header.component.html',
  styleUrls: ['./header.component.css'],
})
export class HeaderComponent implements OnInit {
  activeLanguage: AppLang = 'en'; // Initialize with default value
  private destroy$ = new Subject<void>();
  isWebAllowed = environment.ALLOW_WEB;

  constructor(
    private signalrService: SignalrService,
    private langService: LangService,
    private translate: TranslateService,
  ) {}

  ngOnInit(): void {
    // Initialize language with fallback to 'en' if null
    const initialLang = this.langService.currentLang || 'en';
    this.activeLanguage = initialLang;
    this.translate.use(initialLang);

    // Subscribe to language changes
    this.langService.currentLang$.pipe(takeUntil(this.destroy$)).subscribe(lang => {
      if (lang) {
        this.activeLanguage = lang;
        this.translate.use(lang);
      }
    });

    this.signalrService.onNotificationEvent('ReceiveNotification', (notification: string) => {
      console.log('Notification Hub:', notification);
    });
  }
    switchLanguage(lang: AppLang): void {
    this.langService.setLang(lang);
  }
}
