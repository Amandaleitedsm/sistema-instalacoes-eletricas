import { Dashboard } from './pages/dashboard/dashboard';
import { Routes } from '@angular/router';
import { Login } from './pages/login/login';
import { EsqueciSenha } from './pages/esqueci-senha/esqueci-senha';
import { VerificarCodigo } from './pages/verificar-codigo/verificar-codigo';
import { RedefinirSenha } from './pages/redefinir-senha/redefinir-senha';

export const routes: Routes = [
  { path: '', redirectTo: '/login', pathMatch: 'full' }, // Entrou na raiz, joga pro login
  { path: 'login', component: Login }, // Rota da tomada do login
  { path: 'dashboard', component: Dashboard },
  { path: 'esqueci-senha', component: EsqueciSenha},
  { path: 'verificar-codigo', component: VerificarCodigo},
  { path: 'redefinir-senha', component: RedefinirSenha}
];
