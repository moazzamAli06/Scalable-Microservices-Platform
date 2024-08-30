import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: 'login',
    title: 'Login',
    loadComponent: async () => (await import('./login/login.component')).LoginComponent,
  },
  {
    path: 'signup',
    title: 'Register',
    loadComponent: async () => (await import('./register/register.component')).RegisterComponent,
  },
  {
    path: 'interests',
    title: 'Interests',
    loadComponent: async () => (await import('./interests/interests.component')).InterestsComponent,
  },
  {
    path: 'forget-password',
    title: 'Forget Password',
    loadComponent: async () => (await import('./forgot-password/forgot-password.component')).ForgotPasswordComponent,
  },
];
