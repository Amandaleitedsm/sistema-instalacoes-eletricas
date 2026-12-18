import { ChangeDetectorRef, Component } from '@angular/core';
import { ProfilePipe } from "../../../shared/Pipes/profile.pipe";
import { CommonModule } from '@angular/common';
import { UsuariosService } from '../../../core/services/usuarios.service';

@Component({
  selector: 'app-header',
  imports: [
    ProfilePipe,
    CommonModule
  ],
  templateUrl: './header.html',
  styleUrl: './header.css',
})
export class Header {

  usuarioNome: string = 'Usuário';
  usuarioIniciais: string = 'U';
  temNotificacoes: boolean = false;
  funcao: string = "Nenhum";

  constructor(
    private cdr: ChangeDetectorRef,
    private usuariosService: UsuariosService
  ) {}

  ngOnInit(): void {
    this.carregarDadosUsuario();
  }

  carregarDadosUsuario(): void {
    const email = localStorage.getItem('user_email'); // Ajustado para a chave correta

    if (!email) {
      console.error("Alarme disparado: Nenhum e-mail encontrado no localStorage!");
      return;
    }

    this.usuariosService.listarPorEmail(email).subscribe({
      next: (resposta: any) => {
        this.usuarioNome = resposta.nome;
        this.usuarioIniciais = resposta.nome;
        this.funcao = resposta.role;
        this.cdr.detectChanges();
      },
      error: (erro) => {
        console.error('Falha na conexão ou Token inválido/expirado:', erro);
        if (erro.status === 401) {
          alert('Sessão expirada ou não autenticada. Faça login novamente.');
        }
      }
    });
  }
}
