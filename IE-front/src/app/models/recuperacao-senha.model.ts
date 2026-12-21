export interface LoginRequest {
  email: string;
  senha: string;
}

export interface DadosRecuperacaoSenha {
  email: string;
  codigo: string;
}

export interface EsqueciSenhaRequest {
  email: string;
}

export interface RedefinirSenhaRequest {
  email: string;
  codigo: string;
  novaSenha: string;
}
