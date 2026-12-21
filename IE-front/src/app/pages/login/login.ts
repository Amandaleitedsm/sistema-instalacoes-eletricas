import { Component } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {
  email: string = '';
  senha: string = '';

  constructor(
    private router: Router,
    private readonly authService: AuthService
  ) {}

  fazerLogin() {
    this.authService.login(this.email, this.senha).subscribe({
      next: (resposta: any) => {
        localStorage.setItem('token', resposta.token);
        console.log(resposta)
        localStorage.setItem('user_email', resposta.usuario.email);
        this.router.navigate(['/dashboard']);
      },
      error: (erro) => {
        console.error('Falha na conexão:', erro);
        alert('Curto-circuito! E-mail ou senha incorretos.');
      }

    });
  }
}
