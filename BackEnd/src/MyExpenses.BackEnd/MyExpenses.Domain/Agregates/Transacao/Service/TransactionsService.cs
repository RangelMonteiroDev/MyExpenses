using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyExpenses.Domain.Agregates.Categoria.Entitys;
using MyExpenses.Domain.Agregates.Pessoa.Entitys;
using MyExpenses.Domain.Agregates.Transacao.Entitys;
using MyExpenses.Domain.Agregates.Transacao.Interfaces;

namespace MyExpenses.Domain.Agregates.Transacao.Service
{
    public class TransactionsService : ITransactionsService
    {   
        private readonly ITransactionsRepository _transactionsRepository;

        public TransactionsService(ITransactionsRepository transactionsRepository)
        {
            _transactionsRepository = transactionsRepository;
        }

        public async Task<Transacoes?> ServiceCreateTransactionAsync(string descricao, decimal valor, string tipo,
                Guid categoriaID, Categorias categorias, Guid pessoaID, Pessoas pessoas)
        {
            return await _transactionsRepository.CreateTransactionAsync(descricao, valor, tipo, 
                categoriaID, categorias, pessoaID, pessoas);
        }

        public async Task<bool> ServiceDeleteTransactionAsync(Guid PessoaID)
        {
            return await _transactionsRepository.DeleteTransactionAsync(PessoaID);
        }

        public async Task<List<Transacoes>?> ServiceGetAllTransacoesAsync(bool ativo)
        {
            return await _transactionsRepository.GetAllTransacoesAsync(ativo);
        }

        public async Task<List<Transacoes?>> ServiceGetByIDAsync(Guid PessoaID)
        {
            return await _transactionsRepository.GetByIDAsync(PessoaID);
        }
        public async Task<List<Transacoes?>> ServiceGetByCategoriaIDAsync(Guid PessoaID)
        {
            return await _transactionsRepository.GetByCategoriaIDAsync(PessoaID);
        }
    }
}
