import { Component, Input, Output, EventEmitter, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';

@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [ CommonModule,
    RouterModule ],
  templateUrl: './sidebar.html',
  styleUrls: ['./sidebar.css']
})
export class Sidebar {
  @Input() fechado: boolean = false;
  @Output() onToggle = new EventEmitter<void>();

  menuCatalogoAberto: boolean = false;
  menuAdministracaoAberto: boolean = false;

  constructor(private cdr: ChangeDetectorRef, private router: Router) {}

  alternar() {
    this.onToggle.emit();
    if (!this.fechado) {
      this.menuCatalogoAberto = false;
      this.menuAdministracaoAberto = false;
    }
  }

  toggleCatalogo(event: Event) {
    event.preventDefault();
    event.stopPropagation();
    if (this.fechado) return;
    this.menuCatalogoAberto = !this.menuCatalogoAberto;
    this.menuAdministracaoAberto = false;
    this.cdr.detectChanges(); // Força a tela a atualizar e abrir o submenu
  }

  toggleAdministracao(event: Event) {
    event.preventDefault();
    event.stopPropagation();
    if (this.fechado) return;
    this.menuAdministracaoAberto = !this.menuAdministracaoAberto;
    this.menuCatalogoAberto = false;
    this.cdr.detectChanges(); // Força a tela a atualizar e abrir o submenu
  }

  logout(): void {
    localStorage.removeItem('token');
    localStorage.removeItem('user_email');

    this.router.navigate(['/login']);
  }
}
