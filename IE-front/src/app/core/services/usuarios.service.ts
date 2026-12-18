import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { environment } from "../../environments/environment";

@Injectable({
  providedIn: 'root'
})
export class UsuariosService {

  constructor(private http: HttpClient) {}

  listarPorEmail(email: string) {
    return this.http.get(`${environment.apiUrl}/Usuarios/email`, {
      params: {
        email: email ?? ''
      }});
  }
}
