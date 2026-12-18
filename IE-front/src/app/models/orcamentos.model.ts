import { StatusOrcamento } from "../shared/enums/status-orcamento.enum";

export interface Orcamento {
  idOrcamento: number;
  idCliente: number;
  dataEmissao: Date;
  statusOrcamento: StatusOrcamento;
  descricaoSolicitacao: string;
  previsaoDiasTrabalho: number;
  valorTotalMateriais: number;
  valorTotalServicos: number;
  valorTotalCustosAdicionais: number;
  valorTotalGeral: number;
  idEndereco: number
}
