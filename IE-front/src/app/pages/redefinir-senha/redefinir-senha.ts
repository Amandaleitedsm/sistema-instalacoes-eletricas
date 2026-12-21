import { Component, computed, signal } from '@angular/core';
import { Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { RecuperacaoSenhaStateService } from '../../core/services/recuperacao-senha-state.service';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-redefinir-senha',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './redefinir-senha.html',
  styleUrl: './redefinir-senha.css'
})
export class RedefinirSenha {
  senha = signal('');
  senhaConfirmada = signal('');

  erro = signal('');
  enviando = signal(false);

  senhasNaoCoincidem = computed(() => {
    const s = this.senha();
    const c = this.senhaConfirmada();
    return c.length > 0 && s !== c;
  });

  constructor(
    private readonly recuperacao: RecuperacaoSenhaStateService,
    private router: Router,
    private readonly authService: AuthService
  ) {}

  redefinirSenha() {
    const senhaLimpa = this.senha().trim();

    if (!senhaLimpa || this.senhasNaoCoincidem() || this.enviando()) {
      if (this.senhasNaoCoincidem()) {
        this.erro.set('As senhas não coincidem.');
      }
      return;
    }

    this.enviando.set(true);
    this.erro.set('');

    this.authService.redefinirSenha(this.recuperacao.email(), this.recuperacao.codigo(), senhaLimpa).subscribe({
      next: () => {
        this.enviando.set(false);
        this.router.navigate(['/login']);
      },
      error: (err) => {
        console.error('Falha ao redefinir senha:', err);
        this.erro.set('Não foi possível redefinir a senha. Tente novamente.');
        this.enviando.set(false);
      }
    });
  }
}
