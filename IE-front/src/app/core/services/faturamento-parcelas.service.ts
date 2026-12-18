import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { environment } from "../../environments/environment";

@Injectable({
  providedIn: 'root'
})
export class FaturamenteParcelasService {

  constructor(private http: HttpClient) {}

  listarComData(anoAtual: number, mesAtual: number) {
    return this.http.get(`${environment.apiUrl}/FaturamentoParcelas/data/${anoAtual}/${mesAtual}`);
  }
}
