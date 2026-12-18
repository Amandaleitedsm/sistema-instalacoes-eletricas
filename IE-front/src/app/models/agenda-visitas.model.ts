import { TipoVisita } from "../shared/enums/tipo-visita.enum"

export interface AgendaVisitas {
  idVisita: number,
  idCliente: number,
  idOrcamento: number,
  tipoVisita: TipoVisita,
  dataAgendada: Date,
  observacoesVisita: string
}
