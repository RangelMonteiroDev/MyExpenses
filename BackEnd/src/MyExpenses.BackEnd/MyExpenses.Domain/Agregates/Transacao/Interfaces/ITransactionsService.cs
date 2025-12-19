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
    public interface ITransactionsService
    {
        Task<Transacoes?> ServiceCreateTransactionAsync(string descricao, decimal valor, string tipo,
                Guid categoriaID, Categorias categorias, Guid pessoaID, Pessoas pessoas);
        Task<List<Transacoes?>> ServiceGetByIDAsync(Guid PessoaID);
        Task<List<Transacoes?>> ServiceGetByCategoriaIDAsync(Guid ID);
        Task<List<Transacoes>?> ServiceGetAllTransacoesAsync(bool ativo);
        Task<bool> ServiceDeleteTransactionAsync(Guid PessoaID);
    }
}
