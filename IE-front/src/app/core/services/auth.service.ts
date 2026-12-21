import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { environment } from "../../environments/environment";
import { EsqueciSenhaRequest, DadosRecuperacaoSenha, RedefinirSenhaRequest, LoginRequest } from "../../models/recuperacao-senha.model";

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  constructor(private http: HttpClient) {}

  login(email: string, senha: string) {
    const payload: LoginRequest = {
      email: email.trim().toLowerCase(),
      senha: senha.trim(),
    };

    return this.http.post<void>(`${environment.apiUrl}/Auth/login`, payload);
  }

  esqueciSenha(email: string) {
    const payload: EsqueciSenhaRequest = {
      email: email.trim().toLowerCase(),
    };

    return this.http.post<void>(`${environment.apiUrl}/Auth/esqueci-senha`, payload);
  }

  verificarCodigo(email: string, codigo: string) {
    const payload: DadosRecuperacaoSenha = {
      email: email.trim().toLowerCase(),
      codigo: codigo.trim(),
    };

    return this.http.post<void>(`${environment.apiUrl}/Auth/validar-codigo`, payload);
  }

  redefinirSenha(email: string, codigo: string, novaSenha: string) {
    const payload: RedefinirSenhaRequest = {
      email: email.trim().toLowerCase(),
      codigo: codigo.trim(),
      novaSenha: novaSenha.trim()
    };

    return this.http.post<void>(`${environment.apiUrl}/Auth/redefinir-senha`, payload);
  }
}
