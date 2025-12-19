import type { DtoBase } from "./dto.base";

export interface PessoaDto extends DtoBase {
  pessoaDtoID: string;
  nome: string;
  idade: number;
  ativo: boolean;
}
//DTO: usando para conversão de dados entre API e Front