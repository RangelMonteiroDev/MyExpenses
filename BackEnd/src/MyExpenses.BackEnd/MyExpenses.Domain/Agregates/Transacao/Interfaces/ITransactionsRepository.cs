using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyExpenses.Domain.Agregates.Categoria.Entitys;
using MyExpenses.Domain.Agregates.Pessoa.Entitys;
using MyExpenses.Domain.Agregates.Transacao.Entitys;

namespace MyExpenses.Domain.Agregates.Transacao.Interfaces
{
    public interface ITransactionsRepository
    {
        Task<Transacoes?> CreateTransactionAsync(string descricao, decimal valor, string tipo,
                Guid categoriaID, Categorias categorias, Guid pessoaID, Pessoas pessoas);
        Task<List<Transacoes?>> GetByIDAsync(Guid ID);
        Task<List<Transacoes?>> GetByCategoriaIDAsync(Guid ID);
        Task<List<Transacoes>?> GetAllTransacoesAsync(bool ativo);
        Task<bool> DeleteTransactionAsync(Guid ID);
    }
}
