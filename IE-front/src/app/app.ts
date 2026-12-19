import { Component, signal } from '@angular/core';
import { NavigationEnd, Router, RouterOutlet } from '@angular/router';
import { Sidebar } from './components/layout/sidebar/sidebar';
import { CommonModule } from '@angular/common';
import { filter } from 'rxjs/operators';

@Component({
  selector: 'app-root',
  imports: [CommonModule, RouterOutlet, Sidebar],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  protected readonly title = signal('IE-front');
  mostrarSidebar = signal(false);
  isRetratilFechado = signal(true);

  private readonly rotasSemSidebar = ['/login', '/esqueci-senha', '/verificar-codigo', '/redefinir-senha'];

  constructor(private router: Router) {
    this.router.events
      .pipe(filter((event): event is NavigationEnd => event instanceof NavigationEnd))
      .subscribe((event) => {
        const urlLimpa = event.urlAfterRedirects.split('?')[0].split('#')[0];
        const deveEsconder = this.rotasSemSidebar.some((rota) => urlLimpa.startsWith(rota));

        this.mostrarSidebar.set(!deveEsconder);
        this.isRetratilFechado.set(true); // Fecha ao trocar de rota
      });
  }

  toggleSidebar() {
    this.isRetratilFechado.update((v) => !v);
  }
}
