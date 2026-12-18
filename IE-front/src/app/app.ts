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
  mostrarSidebar = true;
  isRetratilFechado = false;
  private rotasSemSidebar = ['/login'];

  constructor(private router: Router) {
    this.router.events.pipe(
      filter(event => event instanceof NavigationEnd)
    ).forEach((event: any) => {
      this.mostrarSidebar = !this.rotasSemSidebar.includes(event.url);
      this.isRetratilFechado = false; // Reseta ao mudar de página
    });
  }

  // Função para alternar o estado do menu retrátil
  toggleSidebar() {
    this.isRetratilFechado = !this.isRetratilFechado;
  }
}

