import { OrigemContato } from "../shared/enums/origem-contato.enum";

export interface Cliente {
  idCliente: number,
  nomeCompleto: string,
  telefoneContato: string,
  origemContato: OrigemContato
}
