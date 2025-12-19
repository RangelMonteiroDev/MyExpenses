import type { PessoaDto } from "./pessoa.dto";
import type { CategoriaDto } from "./categorias.dto";
import type { DtoBase } from "./dto.base";

export interface TransactionDto extends DtoBase {
  transactionDtoID: string;
  descricao: string;
  tipo: "Despesa" | "Receita";
  valor: number;
  categoriaDtoID: string;
  categoriaDto: CategoriaDto;
  pessoaDtoID: string;
  pessoas: PessoaDto;
}
