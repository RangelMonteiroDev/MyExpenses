// src/api/pessoas.service.ts
import { api } from "./api";
import { type PessoaDto } from "../dtos/pessoa.dto";
import type { pessoaCreate } from "../dtos/pessoaCreate.dto";
import type { pessoaUpdate } from "../dtos/pessoaUpdate.dto";
import type { PessoaDtoID } from "../dtos/pessoa.id.dto";

export const PessoasService = {//Essa classe faz a comunicação entre o meu front e os endpoints da API

  //Metodo que busca dados para listagem
  getAll: async (ativos: boolean) => {
    const response = await api.get<PessoaDto[]>("/pessoas", {
      params: { ativos },
    });
    return console.log("Response data:", response.data), response.data;
  },
  //Metodo que faz cadastramento
  create: async (data: pessoaCreate) => {
    console.log("Criando pessoa no service:", data);
    const response = await api.post("/pessoas", data);
    return response.data;
  },
  //Método que busca dados pelo ID
  getById: async (id: PessoaDtoID) => {
    const data = JSON.stringify(id);
    const response = await api.get<PessoaDto>(`/pessoas/By-Id/${id.PessoaDtoID}`, {
        params: { data },
    });
    return response.data;
  },//Método que faz a atualização de dados 
  update: async (data: pessoaUpdate) => {
    const response = await api.put("/pessoas", data);
    return response.data;
  },//Método que realiza soft delete
  delete: async (id: PessoaDtoID) => {
    console.log("Deletando pessoa no service:", id);
    const response = await api.put("/pessoas/Delete", id)
    return response.data;
  },
};
