import type { DtoBase } from "./dto.base";

export interface CategoriaReceitaDespesaDto extends DtoBase {
  categoriaID: string[];
  descricao: string[];
  finalidade: string[];
  receitaTotal: number[];
  despesaTotal: number[];
  saldo: number[];
}