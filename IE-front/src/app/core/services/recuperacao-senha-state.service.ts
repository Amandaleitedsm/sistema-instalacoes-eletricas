import { Injectable, signal } from '@angular/core';
import { DadosRecuperacaoSenha } from '../../models/recuperacao-senha.model';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})

export class RecuperacaoSenhaStateService {
  private readonly storageKey = 'ie_recuperacao_senha';

  readonly email = signal<string>('');
  readonly codigo = signal<string>('');

  constructor(private http: HttpClient) {
    this.restaurarSessao();
  }

  setEmail(email: string): void {
    const normalizado = email.trim().toLowerCase();
    this.email.set(normalizado);
    this.persistirSessao();
  }

  setCodigo(codigo: string): void {
    const limpo = codigo.trim();
    this.codigo.set(limpo);
    this.persistirSessao();
  }

  definirDados(email: string, codigo: string): void {
    this.email.set(email.trim().toLowerCase());
    this.codigo.set(codigo.trim());
    this.persistirSessao();
  }

  obterDados(): DadosRecuperacaoSenha {
    return {
      email: this.email(),
      codigo: this.codigo(),
    };
  }

  limpar(): void {
    this.email.set('');
    this.codigo.set('');
    sessionStorage.removeItem(this.storageKey);
  }

  private persistirSessao(): void {
    const dados = this.obterDados();
    if (!dados.email && !dados.codigo) {
      sessionStorage.removeItem(this.storageKey);
      return;
    }
    sessionStorage.setItem(this.storageKey, JSON.stringify(dados));
  }

  private restaurarSessao(): void {
    const raw = sessionStorage.getItem(this.storageKey);
    if (!raw) return;

    try {
      const parsed = JSON.parse(raw) as Partial<DadosRecuperacaoSenha>;
      this.email.set((parsed.email ?? '').trim().toLowerCase());
      this.codigo.set((parsed.codigo ?? '').trim());
    } catch {
      sessionStorage.removeItem(this.storageKey);
    }
  }
}
