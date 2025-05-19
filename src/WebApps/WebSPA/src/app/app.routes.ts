import { Routes } from '@angular/router';
import { authGuard, featureFlagGuard } from '@lib/guards';

export const routes: Routes = [
  {
    path: 'auth',
    loadChildren: async () => (await import('@pages/auth')).routes,
    canMatch: [authGuard({ requiresAuthentication: false }), featureFlagGuard],
  },
  /* {
    path: '',
    loadChildren: async () => (await import('@pages/home')).routes,
    canMatch: [authGuard()],
  }, */
  {
    path: 'users/:username',
    loadChildren: async () => (await import('@pages/user')).routes,
    canMatch: [authGuard(), featureFlagGuard],
  },
  {
    path: 'settings',
    loadChildren: async () => (await import('@pages/settings')).routes,
    canMatch: [authGuard(), featureFlagGuard],
  },
  {
    path: '',
    title: 'Dashboard',
    loadComponent: async () => (await import('@pages/dashboard/user/dashboard/dashboard.component')).DashboardComponent,
    canMatch: [authGuard(), featureFlagGuard],
  },
  {
    path: 'welcome',
    title: 'welcome',
    loadComponent: async () => (await import('@pages/welcome/welcome.component')).WelcomeComponent,
    canMatch: [authGuard()],
  },
    {
    path: 'broadcast',
    title: 'Broadcast',
    loadComponent: async () => (await import('@pages/dashboard/user/broadcast/broadcast.component')).BroadcastComponent,
    canMatch: [authGuard()],
  },
  {
    path: '**',
    loadComponent: async () => (await import('@pages/screens/not-found/not-found.component')).NotFoundComponent,
  },
];
