import {api} from "./api";
import {type TransactionDto} from "../dtos/transactions.dto";
import type { transactionsCreate } from "../dtos/transactionsCreate.dto";


export const TransactionsService = {
  getAll: async () => {
    const response = await api.get<TransactionDto[]>("/transactions");
    return response.data;
    },
    create: async (data: transactionsCreate) => {
    const response = await api.post("/transactions", data);
    console.log("Dados enviados para a transacao:" , data);
    return response.data;
  },
}