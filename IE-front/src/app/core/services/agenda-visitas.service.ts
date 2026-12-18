import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { environment } from "../../environments/environment";
import { AgendaVisitas } from "../../models/agenda-visitas.model";

@Injectable({
  providedIn: 'root'
})
export class AgendaVisitasService {

  constructor(private http: HttpClient) {}

  listarPorData(data: string) {
    return this.http.get<AgendaVisitas[]>(`${environment.apiUrl}/AgendaVisitas/data/${data}`);
  }

  listar() {
    return this.http.get<AgendaVisitas[]>(`${environment.apiUrl}/AgendaVisitas`);
  }

  listarProximasVisitas(qtd: number) {
    return this.http.get<AgendaVisitas[]>(`${environment.apiUrl}/AgendaVisitas/proximas-visitas/${qtd}`);
  }
}
