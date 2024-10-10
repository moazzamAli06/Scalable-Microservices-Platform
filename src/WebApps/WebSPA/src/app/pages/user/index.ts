import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    title: 'Profile',
    loadComponent: async () => (await import('./profile/profile.component')).ProfileComponent,
  },
  {
    path: 'business-company',
    title: 'Business Company',
    loadComponent: async () => (await import('./business-company/business-company.component')).BusinessCompanyComponent,
  },
];
