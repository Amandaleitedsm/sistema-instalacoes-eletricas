import { ChangeDetectorRef, Component } from '@angular/core';
import { CurrencyUtil } from "../../../shared/Pipes/currency.pipe";
import { FaturamenteParcelasService } from '../../../core/services/faturamento-parcelas.service';
import { AgendaVisitasService } from '../../../core/services/agenda-visitas.service';
import { OrcamentosService } from '../../../core/services/orcamentos.service';
import { RedirectCommand, Router } from '@angular/router';

@Component({
  selector: 'app-cards',
  imports: [CurrencyUtil],
  templateUrl: './cards.html',
  styleUrl: './cards.css',
})
export class Cards {
  metrics: any = {
    totalOrcamentosPendentes: 0,
    visitasAgendadasHoje: 0,
    faturamentoPrevisto: 0,
    servicosAndamento: 0
  };

  constructor(
    private router: Router,
    private cdr: ChangeDetectorRef,
    private parcelaService: FaturamenteParcelasService,
    private orcamentosService: OrcamentosService,
    private agendaService: AgendaVisitasService
  ) {}

  ngOnInit(): void {
    this.carregarDadosPainel();
  }

  carregarDadosPainel(): void {;
    this.carregarDadosOrcamento();
    this.carregarDadosVisitas();
    this.carregarFaturamentoPrevisto();
  }

  carregarDadosOrcamento(): void {
    this.orcamentosService.listarPorStatus(1).subscribe({
      next: (resposta: any) => {
        this.metrics.totalOrcamentosPendentes = Array.isArray(resposta) ? resposta.length : resposta;
        this.cdr.detectChanges();
      },
      error: (erro) => {
        console.error('Falha na conexão ou Token inválido/expirado:', erro);
        if (erro.status === 401) {
          alert('Sessão expirada ou não autenticada. Faça login novamente.');
          this.router.navigate(['/login']);
        }
      }
    });
  }

  carregarDadosVisitas(): void {
    const dataHoje = new Date().toISOString().split('T')[0];
    this.agendaService.listarPorData(dataHoje).subscribe({
      next: (resposta: any) => {
        this.metrics.visitasAgendadasHoje = Array.isArray(resposta) ? resposta.length : resposta;
        this.cdr.detectChanges();
      },
      error: (erro) => {
        console.error('Falha na conexão ou Token inválido/expirado:', erro);
        if (erro.status === 401) {
          alert('Sessão expirada ou não autenticada. Faça login novamente.');
          this.router.navigate(['/login']);
        }
      }
    });
  }

  carregarServicosAndamento(): void {
    this.orcamentosService.listarPorStatus(5).subscribe({
      next: (resposta: any) => {
        this.metrics.servicosAndamento = Array.isArray(resposta) ? resposta.length : resposta;
        this.cdr.detectChanges();
      },
      error: (erro) => {
        console.error('Falha na conexão ou Token inválido/expirado:', erro);
        if (erro.status === 401) {
          alert('Sessão expirada ou não autenticada. Faça login novamente.');
          this.router.navigate(['/login']);
        }
      }
    });
  }

  carregarFaturamentoPrevisto(): void {
    const dataAtual = new Date();
    const anoAtual = dataAtual.getFullYear();
    const mesAtual = dataAtual.getMonth();
    this.parcelaService.listarComData(anoAtual, mesAtual).subscribe({
      next: (resposta: any) => {
        const faturamentoTotal = resposta.reduce((soma: any, item: { valorParcela: number; }) => {
        const valorParcela = item.valorParcela || 0;

        return soma + valorParcela;
      }, 0);
        this.metrics.faturamentoPrevisto = faturamentoTotal;
        this.cdr.detectChanges();
      },
      error: (erro) => {
        console.error('Falha na conexão ou Token inválido/expirado:', erro);
        if (erro.status === 401) {
          alert('Sessão expirada ou não autenticada. Faça login novamente.');
          this.router.navigate(['/login']);
        }
      }
    });
  }
}
