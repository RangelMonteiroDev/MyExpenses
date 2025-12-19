import type { DtoBase } from "./dto.base";

export interface pessoaUpdate extends DtoBase {
   
  PessoaDtoID: string;  
  nome: string;
  idade: number;
}