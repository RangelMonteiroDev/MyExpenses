import { api } from "./api";
import { type CategoriaDto } from "../dtos/categorias.dto";
import type { categoriaCreate } from "../dtos/categoriaCreate.dto";
import type { CategoriaDtoID } from "../dtos/categoria.id.dto";

export const CategoriasService = {
  getAll: async (ativos : boolean) => {
    const response = await api.get<CategoriaDto[]>("/categorias", {
      params: { ativos },
    });
    return response.data;
  },
  create: async (data: categoriaCreate) => {
    console.log("Criando categoria no service:", data);
    const response = await api.post("/categorias", data);
    return response.data;
  },
  getById: async (id: CategoriaDtoID) => {
    const response = await api.get<CategoriaDto>(`/categorias/By-Id/${id.CategoriaDtoID}`, {
        params: { id },
    });

    return response.data;
  },
  update: async (id: string, data: categoriaCreate) => {
    const response = await api.put(`/categorias/${id}`, data);
    return response.data;
  },
  delete: async (id: string) => {
    const response = await api.delete(`/categorias/${id}`);
    return response.data;
  },
};