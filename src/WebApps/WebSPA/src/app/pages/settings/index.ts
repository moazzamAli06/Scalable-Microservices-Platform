import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: 'accessibility',
    title: 'Accessibility settings',
    loadComponent: async () => (await import('./accessibility/accessibility.component')).AccessibilityComponent,
  },
  {
    path: 'account',
    title: 'Account settings',
    loadComponent: async () => (await import('./account/account.component')).AccountComponent,
  },
  {
    path: 'user/:id',
    title: 'User Profile',
    loadComponent: async () => (await import('./account/account.component')).AccountComponent,
  },
  {
    path: 'edit-profile',
    title: 'Edit Profile',
    loadComponent: async () => (await import('./edit-profile/edit-profile.component')).EditProfileComponent,
  },
  {
    path: 'edit-business/:id',
    title: 'Edit Business',
    loadComponent: async () => (await import('./edit-business/edit-business.component')).EditBusinessComponent,
  },
  {
    path: 'add-business',
    title: 'Add Business',
    loadComponent: async () => (await import('./edit-business/edit-business.component')).EditBusinessComponent,
  },
  {
    path: 'edit-holding/:id',
    title: 'Edit Holding Company',
    loadComponent: async () => (await import('./holding-company/holding-company.component')).HoldingCompanyComponent,
  },
  {
    path: 'add-holding',
    title: 'Edit Holding Company',
    loadComponent: async () => (await import('./holding-company/holding-company.component')).HoldingCompanyComponent,
  },
  {
    path: 'appearance',
    title: 'Appearance settings',
    loadComponent: async () => (await import('./appearance/appearance.component')).AppearanceComponent,
  },
  {
    path: 'network',
    title: 'Network',
    loadComponent: async () => (await import('./network/network.component')).NetworkComponent,
  },
];
