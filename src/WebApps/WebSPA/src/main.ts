import 'zone.js';
import { bootstrapApplication } from '@angular/platform-browser';
import { AppComponent } from './app/app.component';
import { appConfig } from './app/app.config';

bootstrapApplication(AppComponent, appConfig)
  .then(() => {
    const splash = document.getElementById('app-splash');
    if (splash) {
      splash.style.display = 'none';
    }
  })
  .catch(error => {
    console.error(error);
    // Best effort: hide splash even if bootstrap errors to avoid blocking screen
    const splash = document.getElementById('app-splash');
    if (splash) {
      splash.style.display = 'none';
    }
  });
