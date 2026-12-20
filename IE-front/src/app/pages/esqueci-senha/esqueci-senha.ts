import { Component, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { RecuperacaoSenhaService } from '../../core/services/recuperacao-senha.service';

@Component({
  selector: 'app-esqueci-senha',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './esqueci-senha.html',
  styleUrl: './esqueci-senha.css'
})
export class EsqueciSenha {
  email = '';
  enviando = signal(false);
  mensagem = signal('');
  erro = signal('');

  constructor(
    private router: Router,
    private http: HttpClient,
    private readonly recuperacao: RecuperacaoSenhaService
  ) {}

  enviarCodigo() {
    const emailLimpo = this.email.trim();
    if (!emailLimpo || this.enviando()) return;

    this.enviando.set(true);
    this.mensagem.set('');
    this.erro.set('');

    const urlApi = 'https://localhost:7116/api/Auth/esqueci-senha';
    const payload = { email: emailLimpo };

    this.http.post(urlApi, payload).subscribe({
      next: () => {
        this.enviando.set(false);
        this.recuperacao.setEmail(emailLimpo)
        this.router.navigate(['/verificar-codigo']);
      },
      error: (err) => {
        console.error('Falha ao solicitar recuperação de senha:', err);
        this.erro.set('Não foi possível enviar a solicitação agora. Tente novamente.');
        this.enviando.set(false);
      }
    });
  }
}
