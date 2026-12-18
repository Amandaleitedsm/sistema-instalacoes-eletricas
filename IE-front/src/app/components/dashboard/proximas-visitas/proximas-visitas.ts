import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TipoVisita } from '../../../shared/enums/tipo-visita.enum';
import { AgendaVisitasService } from '../../../core/services/agenda-visitas.service';

@Component({
  selector: 'app-proximas-visitas',
  imports: [
    CommonModule
  ],
  templateUrl: './proximas-visitas.html',
  styleUrl: './proximas-visitas.css',
})
export class ProximasVisitas implements OnInit {

  proximasVisitas: any[] = [];

  constructor(

    private cdr: ChangeDetectorRef,
    private agendaService: AgendaVisitasService
  ){};

  ngOnInit(): void {
    this.obterProximasVisitas();
  }

  obterProximasVisitas(){
    this.agendaService.listarProximasVisitas(3).subscribe({
      next: (resposta: any) => {
        this.proximasVisitas = resposta;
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

  obterIconeAcao(tipo: TipoVisita): string {

    switch (tipo) {
        case TipoVisita.Instalacao:
            return 'fa-screwdriver-wrench';
        case TipoVisita.Tecnica:
            return 'fa-eye';
        default:
            return 'fa-circle';
    }
  }


}
