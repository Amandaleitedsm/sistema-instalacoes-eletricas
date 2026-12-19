import { Component, OnInit, computed, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-verificar-codigo',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './verificar-codigo.html',
  styleUrl: './verificar-codigo.css'
})
export class VerificarCodigo implements OnInit {
  codigo = '';
  erro = signal('');
  enviando = signal(false);
  email = signal('');
  emailMascarado = computed(() => mascararEmail(this.email()));

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private http: HttpClient
  ) {}

  ngOnInit() {
    const emailParam = this.route.snapshot.queryParamMap.get('email') ?? '';
    this.email.set(emailParam);
  }

  verificarCodigo() {
    const codigoLimpo = this.codigo.trim();
    const emailAtual = this.email().trim();

    if (!emailAtual || !codigoLimpo || this.enviando()) {
      this.erro.set('Informe o código enviado para o seu e-mail.');
      return;
    }

    this.enviando.set(true);
    this.erro.set('');

    const urlApi = 'https://localhost:7116/api/Auth/validar-codigo';
    const payload = {
      email: emailAtual,
      codigo: codigoLimpo
    };

    this.http.post<any>(urlApi, payload).subscribe({
      next: (res) => {
        this.enviando.set(false);
        // Se tiver tela de redefinir senha, troque para '/redefinir-senha'
        this.router.navigate(['/redefinir-senha'], {
          queryParams: res?.codigo ? { token: res.codigo } : undefined
        });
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
