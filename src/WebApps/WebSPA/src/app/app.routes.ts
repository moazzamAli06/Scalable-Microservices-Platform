import { Routes } from '@angular/router';
import { authGuard } from '@lib/guards';

export const routes: Routes = [
  {
    path: 'auth',
    loadChildren: async () => (await import('@pages/auth')).routes,
    canMatch: [authGuard({ requiresAuthentication: false })],
  },
  /* {
    path: '',
    loadChildren: async () => (await import('@pages/home')).routes,
    canMatch: [authGuard()],
  }, */
  {
    path: 'settings',
    loadChildren: async () => (await import('@pages/settings')).routes,
    canMatch: [authGuard()],
  },
  {
    path: '',
    title: 'Dashboard',
    loadComponent: async () => (await import('@pages/dashboard/user/dashboard/dashboard.component')).DashboardComponent,
    canMatch: [authGuard()],
  },
  {
    path: 'ecosystem',
    title: 'Ecosystem',
    loadComponent: async () => (await import('@pages/ecosystem/ecosystem.component')).EcosystemComponent,
    canMatch: [authGuard()],
  },
  {
    path: 'ecosystem/company-detail/:id',
    title: 'Company Detail',
    loadComponent: async () => (await import('@pages/settings/company-detail/company-detail.component')).CompanyDetailComponent,
  },
  {
    path: 'welcome',
    title: 'Welcome',
    loadComponent: async () => (await import('@pages/welcome/welcome.component')).WelcomeComponent,
    canMatch: [authGuard()],
  },
  {
    path: 'super-admin',
    title: 'Super Admin Dashboard',
    loadComponent: async () => (await import('@pages/super-admin/dashboard/dashboard.component')).DashboardComponent,
    canMatch: [authGuard()],
  },
  {
    path: 'super-admin/broadcast',
    title: 'Broadcast',
    loadComponent: async () => (await import('@pages/super-admin/broadcast/broadcast.component')).BroadcastComponent,
    canMatch: [authGuard()],
  },
   {
    path: 'super-admin/user',
    title: 'Super Admin User',
    loadComponent: async () => (await import('@pages/super-admin/user/user.component')).UserComponent,
    canMatch: [authGuard()],
  },
  {
    path: 'super-admin/requests',
    title: 'Requests',
    loadComponent: async () => (await import('@pages/super-admin/requests/requests.component')).RequestsComponent,
    canMatch: [authGuard()],
  },
  {
    path: 'broadcast',
    title: 'Broadcast',
    loadComponent: async () => (await import('@pages/dashboard/user/broadcast/broadcast.component')).BroadcastComponent,  
    canMatch: [authGuard()],
  },
  {
    path: 'company-card-template',
    title: 'Company Card Template',
    loadComponent: async () => (await import('@pages/company-card-template/company-card-template.component')).CompanyCardTemplateComponent,
    canMatch: [authGuard()],
  },
  {
    path: 'eco',
    title: 'Ecosystem',
    loadComponent: async () => (await import('@pages/eco/eco.component')).EcoComponent
  },
  {
    path: '**',
    loadComponent: async () => (await import('@pages/screens/not-found/not-found.component')).NotFoundComponent,
  },
  
];
