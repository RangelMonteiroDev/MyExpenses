import type { DtoBase } from "./dto.base";

export interface PessoaReceitaDespesaDto extends DtoBase {
  pessoaID: string[];
  nome: string[];
  idade: number[];
  receitaTotal: number[];
  despesaTotal: number[];
  saldo: number[];
}
