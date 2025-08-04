import { Component, OnInit } from '@angular/core';
import { storage } from '@lib/utils'; // Import your storage utility
import { TranslateModule } from '@ngx-translate/core'; // Import TranslateModule for translation support

@Component({
  selector: 'app-welcome',
  standalone: true,
  imports: [TranslateModule],
  templateUrl: './welcome.component.html',
  styles: ``,
})
export class WelcomeComponent implements OnInit {
  name: string = 'Guest'; // Default fallback

  ngOnInit() {
    this.loadUserName();
  }

  loadUserName() {
    const userName = storage.getUserName();
    if (userName) {
      this.name = userName; // Assign the name if available
    } else {
      console.warn('User name not found in storage');
    }
  }
}
