import { ChangeDetectorRef, Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { DateUtil } from "../../../shared/Pipes/date.pipe";
import { CurrencyUtil } from "../../../shared/Pipes/currency.pipe";
import { catchError, forkJoin, map, of, switchMap } from 'rxjs';
import { OrcamentosService } from '../../../core/services/orcamentos.service';
import { ClientesService } from '../../../core/services/clientes.service';

@Component({
  selector: 'app-ultimos-orcamentos',
  imports: [CommonModule, DateUtil, CurrencyUtil],
  templateUrl: './ultimos-orcamentos.html',
  styleUrl: './ultimos-orcamentos.css',
})
export class UltimosOrcamentos {

  ultimosOrcamentos: any[] = [];

  constructor(
    private cdr: ChangeDetectorRef,
    private orcamentosService: OrcamentosService,
    private clientesService: ClientesService
  ) {}

  ngOnInit(): void {
    this.carregarUltimosOrcamentos();
  }

  carregarUltimosOrcamentos(): void {
    this.orcamentosService.listar().pipe(
      switchMap((orcamentos: any[]) => {
        if (!orcamentos || orcamentos.length === 0) {
          return of([]);
        }

        const requisicoesClientes = orcamentos.map(orcamento =>
          this.clientesService.listarPorId(orcamento.idCliente).pipe(
            map(cliente => ({
              ...orcamento,
              nomeCliente: cliente ? cliente.nomeCompleto : 'Cliente Desconhecido'
            })),
            catchError(() => of({ ...orcamento, nomeCliente: 'Erro ao carregar' }))
          )
        );

        return forkJoin(requisicoesClientes);
      })
    ).subscribe({
      next: (orcamentosComCliente: any[]) => {
        this.ultimosOrcamentos = orcamentosComCliente;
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

  novoOrcamento(): void {
    // Lógica para abrir modal ou redirecionar para tela de cadastro
  }
}
