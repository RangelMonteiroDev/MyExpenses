import { useEffect, useState } from "react";
import { TransactionsService } from "../../api/transactions.service";
import { type TransactionDto } from "../../dtos/transactions.dto";
import { Link } from "react-router-dom";

export function Transactions() {
  const [transactions, setTransactions] = useState<TransactionDto[]>([]);
    useEffect(() => {
    TransactionsService.getAll().then(setTransactions);
  }, []);

  return (
    <div>
      <h1>Transactions</h1>
      <ul>
        {transactions.map((t) => (
            <li key={t.transactionDtoID}>
            {t.descricao} - {t.tipo} - {t.valor} - {t.categoriaDto.descricao} - {t.pessoas.nome}
          </li>
        ))}
      </ul>
      <Link to="/transactions/form">
        <button>
          Adicionar Transaction
        </button>
      </Link>
    </div>
  );
}