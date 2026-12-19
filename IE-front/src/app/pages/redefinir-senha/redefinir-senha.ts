import { Component, OnInit, computed, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-redefinir-senha',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './redefinir-senha.html',
  styleUrl: './redefinir-senha.css'
})
export class RedefinirSenha implements OnInit {
  senha = signal('');
  senhaConfirmada = signal('');
  email = '';
  codigo = '';

  erro = signal('');
  enviando = signal(false);

  senhasNaoCoincidem = computed(() => {
    const s = this.senha();
    const c = this.senhaConfirmada();
    return c.length > 0 && s !== c;
  });

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private http: HttpClient
  ) {}

  ngOnInit() {
    this.email = this.route.snapshot.queryParamMap.get('email') ?? '';
    this.codigo = this.route.snapshot.queryParamMap.get('codigo') ?? '';
  }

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

    const urlApi = 'https://localhost:7116/api/Auth/redefinir-senha';
    const payload = {
      email: this.email,
      codigo: this.codigo,
      novaSenha: senhaLimpa
    };

    this.http.post<any>(urlApi, payload).subscribe({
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
