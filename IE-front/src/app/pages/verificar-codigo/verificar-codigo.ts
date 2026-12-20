import { Component, OnInit, computed, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { RecuperacaoSenhaService } from '../../core/services/recuperacao-senha.service';

@Component({
  selector: 'app-verificar-codigo',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './verificar-codigo.html',
  styleUrl: './verificar-codigo.css'
})
export class VerificarCodigo {
  codigo = '';
  erro = signal('');
  enviando = signal(false);
  emailMascarado = computed(() => mascararEmail(this.recuperacao.email()));

  constructor(
    private router: Router,
    private http: HttpClient,
    private readonly recuperacao: RecuperacaoSenhaService
  ) {}

  verificarCodigo() {
    const codigoLimpo = this.codigo.trim();

    if (!codigoLimpo || this.enviando()) {
      this.erro.set('Informe o código enviado para o seu e-mail.');
      return;
    }

    this.enviando.set(true);
    this.erro.set('');

    const urlApi = 'https://localhost:7116/api/Auth/validar-codigo';
    const payload = {
      email: this.recuperacao.email(),
      codigo: codigoLimpo
    };

    this.http.post<any>(urlApi, payload).subscribe({
      next: (res) => {
        this.enviando.set(false);
        this.recuperacao.setCodigo(codigoLimpo);
        this.router.navigate(['/redefinir-senha']);
      },
      error: (err) => {
        console.error('Falha ao verificar o código:', err);
        this.erro.set('Código inválido ou expirado. Tente novamente.');
        this.enviando.set(false);
      }
    });
  }
}

function mascararEmail(email: string): string {
  const [usuario, dominio] = email.split('@');
  if (!usuario || !dominio) return email;

  const visivel = usuario.slice(0, 2);
  const oculto = '*'.repeat(Math.max(usuario.length - 2, 2));

  const partesDominio = dominio.split('.');
  const nomeDominio = partesDominio[0] ?? '';
  const extensao = partesDominio.slice(1).join('.');
  const dominioMascarado = '*'.repeat(Math.max(nomeDominio.length, 3));

  return extensao
    ? `${visivel}${oculto}@${dominioMascarado}.${extensao}`
    : `${visivel}${oculto}@${dominioMascarado}`;
}
