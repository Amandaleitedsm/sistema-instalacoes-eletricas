import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { environment } from "../../environments/environment";
import { Orcamento } from "../../models/orcamentos.model";

@Injectable({
  providedIn: 'root'
})
export class OrcamentosService {

  constructor(private http: HttpClient) {}

  listarPorStatus(status: number) {
    return this.http.get<Orcamento[]>(`${environment.apiUrl}/Orcamentos/status/${status}`);
  }

  listar() {
    return this.http.get<Orcamento[]>(`${environment.apiUrl}/Orcamentos`);
  }
}
