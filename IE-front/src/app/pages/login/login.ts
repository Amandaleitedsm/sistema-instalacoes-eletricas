import { Component } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http'; // O cabo de rede!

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

  // Injetamos o Router (GPS) e o HttpClient (Cabo de Rede)
  constructor(
    private router: Router,
    private http: HttpClient
  ) {}

  fazerLogin() {
    // 1. O endereço exato do seu backend C# (Troque a porta 5000/7000 pela sua porta real do Swagger)
    const urlDaSuaApi = 'https://localhost:7116/api/Auth/login';

    // 2. Montamos o pacote de dados EXATAMENTE como a sua DTO do C# espera
    const dadosLogin = {
      email: this.email,
      senha: this.senha
    };

    this.http.post(urlDaSuaApi, dadosLogin).subscribe({

      next: (resposta: any) => {
        localStorage.setItem('token', resposta.token);
        console.log(resposta)
        localStorage.setItem('user_email', resposta.usuario.email);
        this.router.navigate(['/dashboard']);
      },

      // Se o C# disser "Erro 401/400" (Senha errada, usuário não existe):
      error: (erro) => {
        console.error('Falha na conexão:', erro);
        alert('Curto-circuito! E-mail ou senha incorretos.');
      }

    });
  }
}
