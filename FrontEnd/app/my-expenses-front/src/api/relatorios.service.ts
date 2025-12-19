import {api} from "./api";
import { type PessoaReceitaDespesaDto } from "../dtos/relarios.pessoa.receita.dto";
import type { CategoriaReceitaDespesaDto } from "../dtos/relatorio.categoria.receita.dto";

export const RelatoriosService = {
  getReceitaDespesaPorPessoa: async () => {
    const response = await api.get<PessoaReceitaDespesaDto>("/pessoas/Receita-Despesa");
    return response.data;
  },
  getReceitaDespesaPorCategoria: async () => {
    const response = await api.get<CategoriaReceitaDespesaDto>("/categorias/Receita-Despesa");
    return response.data;
  },
}