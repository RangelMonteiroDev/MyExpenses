import type { DtoBase } from "./dto.base";

export interface categoriaCreate extends DtoBase {
  descricao: string;
  finalidade: "Despesa" | "Receita" | "Despesa e Receita";
  
}
