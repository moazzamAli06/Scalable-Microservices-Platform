import { Routes } from '@angular/router';
import { CanDeactivateGuard } from '@lib/guards/can-deactivate.guard';

export const routes: Routes = [
  {
    path: 'account',
    title: 'Account settings',
    loadComponent: async () => (await import('./account/account.component')).AccountComponent,
  },
  {
    path: 'account/manage/:id',
    title: 'Manage Account',
    loadComponent: async () => (await import('./account/manage/manage.component')).ManageComponent,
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
    canDeactivate: [CanDeactivateGuard],
  },
  {
    path: 'edit-business/:id',
    title: 'Edit Business',
    loadComponent: async () => (await import('./edit-business/edit-business.component')).EditBusinessComponent,
    canDeactivate: [CanDeactivateGuard],
  },
  {
    path: 'add-business',
    title: 'Add Business',
    loadComponent: async () => (await import('./edit-business/edit-business.component')).EditBusinessComponent,
    canDeactivate: [CanDeactivateGuard],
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
    path: 'network',
    title: 'Network',
    loadComponent: async () => (await import('./network/network.component')).NetworkComponent,
  },
  {
    path: 'company-detail',
    title: 'Company Detail',
    loadComponent: async () => (await import('./company-detail/company-detail.component')).CompanyDetailComponent,
  }
];
