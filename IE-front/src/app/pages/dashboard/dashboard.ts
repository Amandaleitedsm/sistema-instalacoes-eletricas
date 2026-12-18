import { CommonModule } from '@angular/common';
import { UltimosOrcamentos } from "../../components/dashboard/ultimos-orcamentos/ultimos-orcamentos";
import { Header } from "../../components/dashboard/header/header";
import { Cards } from "../../components/dashboard/cards/cards";
import { ProximasVisitas } from '../../components/dashboard/proximas-visitas/proximas-visitas';
import { Component } from '@angular/core';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    UltimosOrcamentos,
    Header,
    Cards,
    ProximasVisitas
],
  templateUrl: './dashboard.html',
  styleUrls: ['./dashboard.css']
})
export class Dashboard  {
  detalharOrcamento(id: number): void {
    // Lógica para visualizar detalhes ou gerar PDF
  }
}
