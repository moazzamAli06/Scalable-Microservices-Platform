import { Component, OnInit } from '@angular/core';

@Component({
  selector: 'app-welcome',
  standalone: true,
  imports: [],
  templateUrl: './welcome.component.html',
  styles: ``
})
export class WelcomeComponent implements OnInit {
  name: string = ''; // Initialize name

  ngOnInit() {
    this.loadUserName();
  }

  loadUserName() {
    // Check if 'userDetail' exists in localStorage
    const userDetailStr = localStorage.getItem('userDetail');
    
    if (userDetailStr) {
      const userDetail = JSON.parse(userDetailStr);
      this.name = userDetail.name; // Assign the name
    } else {
      console.warn('userDetail not found in localStorage');
      this.name = 'Guest'; // Fallback if no user data
    }
  }
}
