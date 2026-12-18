import { Dashboard } from './pages/dashboard/dashboard';
import { Routes } from '@angular/router';
import { Login } from './pages/login/login';

export const routes: Routes = [
  { path: '', redirectTo: '/login', pathMatch: 'full' }, // Entrou na raiz, joga pro login
  { path: 'login', component: Login }, // Rota da tomada do login
  { path: 'dashboard', component: Dashboard }
];
