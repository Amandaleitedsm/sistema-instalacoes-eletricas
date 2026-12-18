import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { environment } from "../../environments/environment";
import { Orcamento } from "../../models/orcamentos.model";
import { Cliente } from "../../models/cliente.model";

@Injectable({
  providedIn: 'root'
})
export class ClientesService {

  constructor(private http: HttpClient) {}

  listarPorId(id: number) {
    return this.http.get<Cliente>(`${environment.apiUrl}/Clientes/${id}`);
  }

  listar() {
    return this.http.get<Cliente[]>(`${environment.apiUrl}/Clientes`);
  }
}
