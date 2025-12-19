import type { DtoBase } from "./dto.base";

export interface pessoaCreate extends DtoBase {
  nome: string;
  idade: number;
}