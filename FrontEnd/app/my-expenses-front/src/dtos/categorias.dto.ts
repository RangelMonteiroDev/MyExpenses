import type { DtoBase } from "./dto.base";

export interface CategoriaDto extends DtoBase {
  categoriaID: string;
  descricao: string
  finalidade: string
}
