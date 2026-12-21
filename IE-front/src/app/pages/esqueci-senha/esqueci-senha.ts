import { RecuperacaoSenhaStateService } from './../../core/services/recuperacao-senha-state.service';
import { Component, signal } from '@angular/core';
import { Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../core/services/auth.service';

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
    private readonly recuperacaoSenhaStateService: RecuperacaoSenhaStateService,
    private readonly authService: AuthService
  ) {}

  enviarCodigo() {
    const emailLimpo = this.email.trim();
    if (!emailLimpo || this.enviando()) return;

    this.enviando.set(true);
    this.mensagem.set('');
    this.erro.set('');

    this.authService.esqueciSenha(emailLimpo).subscribe({
      next: () => {
        this.enviando.set(false);
        this.recuperacaoSenhaStateService.setEmail(emailLimpo)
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
