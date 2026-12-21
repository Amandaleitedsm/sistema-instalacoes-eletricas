import { Component, OnInit, inject, signal } from '@angular/core';
import { AgendaVisitasService } from '../../../core/services/agenda-visitas.service';
import { AgendaVisitas } from '../../../models/agenda-visitas.model';
import { TipoVisita } from '../../../shared/enums/tipo-visita.enum';
import { CommonModule } from '@angular/common';
import { ClientesService } from '../../../core/services/clientes.service';

@Component({
  selector: 'app-proximas-visitas',
  templateUrl: './proximas-visitas.html',
  styleUrl: './proximas-visitas.css',
  imports: [ CommonModule ]
})
export class ProximasVisitas implements OnInit {
  qtd: number = 5;
  visitas = signal<AgendaVisitas[]>([]);
  carregando = signal(true);
  erro = signal('');

  ngOnInit(): void {
    this.carregarVisitas();
  }

  constructor (
    private readonly agendaService: AgendaVisitasService,
    private readonly clientesService: ClientesService
  ){}

  private carregarVisitas(): void {
    this.carregando.set(true);
    this.erro.set('');

    this.agendaService.listarProximasVisitas(this.qtd).subscribe({
      next: (lista) => {
        this.visitas.set(lista);
        this.carregando.set(false);
      },
      error: () => {
        this.erro.set('Não foi possível carregar as próximas visitas.');
        this.carregando.set(false);
      },
    });
  }

  protected obterNomeCliente (idCliente: number): string {
    var nomeCliente: string = '';

    this.clientesService.listarPorId(idCliente).subscribe({
      next: (res) => {
        nomeCliente = res.nomeCompleto;
      },
      error: (err) => {
        console.error('Falha ao verificar o código:', err);
        this.erro.set('Não foi possível buscar o nome do cliente.');
      }
    });

    return nomeCliente;
  }

  protected obterIconeCliente(tipoVisita: TipoVisita): string {
    if (tipoVisita == TipoVisita.Instalacao)
      return "fa-screwdriver-wrench";
    if (tipoVisita == TipoVisita.Tecnica)
      return "fa-helmet-safety";
    return "fa-border-none";
  }
}


