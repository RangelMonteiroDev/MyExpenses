using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using Microsoft.EntityFrameworkCore;
using MyExpenses.Domain.Agregates.Categoria.Entitys;
using MyExpenses.Domain.Agregates.Pessoa.Entitys;
using MyExpenses.Domain.Agregates.Pessoa.ValueObjects;
using MyExpenses.Domain.Agregates.Transacao.Entitys;
using MyExpenses.Domain.Agregates.Transacao.Interfaces;
using MyExpenses.Infrastructure.Contexts;
using MyExpenses.Infrastructure.Interfaces;

namespace MyExpenses.Infrastructure.Repositorys
{
    public class TransactionsRepository : ITransactionsRepository
    {
        private readonly IUnityOfWork _unityOfWork;
        private readonly PostgreDbContext _postgreDbContext;
        public TransactionsRepository(IUnityOfWork unityOfWork, PostgreDbContext postgreDbContext)
        {
            _unityOfWork = unityOfWork;
            _postgreDbContext = postgreDbContext;
        }
        public async Task<Transacoes?> CreateTransactionAsync(string descricao, decimal valor, string tipo,
                Guid categoriaID, Categorias categorias, Guid pessoaID, Pessoas pessoas)
        {
            try
            {
                await _unityOfWork.BeginTransactionAsync();

                var tipoTransacao = "";

                if (tipo == "despesa" || tipo == "Despesa")
                {
                    tipoTransacao = "Despesa";
                }
                else if(tipo == "Receita" || tipo =="receita")
                {
                    tipoTransacao = "Receita";
                }

                var transaction = Transacoes.Create(descricao, valor, tipoTransacao, categoriaID,
                    categorias, pessoaID, pessoas);
                await _postgreDbContext.transacoes.AddAsync(transaction);
                await _postgreDbContext.SaveChangesAsync();
                await _unityOfWork.CommitAsync();
                return transaction;

            }
            catch (Exception ex)
            {
                await _unityOfWork.RollBackAsync();
                throw new Exception(ex.Message);
            }
        }

        public async Task<bool> DeleteTransactionAsync(Guid ID)
        {
            try
            {
                await _unityOfWork.BeginTransactionAsync();
                await _postgreDbContext.transacoes.Where(t => t.PessoaID == ID).ExecuteDeleteAsync();
                await _unityOfWork.CommitAsync();
                await _postgreDbContext.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                await _unityOfWork.RollBackAsync();
                throw new Exception(ex.Message);
            }
        }

        public async Task<List<Transacoes>?> GetAllTransacoesAsync(bool ativo)
        {
            return await _postgreDbContext.transacoes
            .Where(t => t.Pessoa.Ativo == true)//Busa transações de usuários ativos
            .Select(t => new Transacoes(//cria uma instancia com os dadaos encontrados
                t.TransactionID,
                t.Descricao.Value,
                t.Valor.Value,
                t.Tipo.Value,

                t.CategoriaID,
                new Categorias(//instancia da entity categoria que tem possiu relação 1 ..*
                    t.CategoriaID,
                    t.Categoria.Descricao.Value,
                    t.Categoria.Finalidade.Value
                ),

                t.PessoaID,
                new Pessoas(//instancia da entity pessoa que tem possiu relação 1 ..*
                    t.PessoaID,
                    t.Pessoa.Nome.Value,
                    t.Pessoa.Idade.Value,
                    t.Pessoa.Ativo
                )
            ))
            .ToListAsync();//transformando em lista antes de retornar
        }

        public async Task<List<Transacoes?>> GetByIDAsync(Guid ID)
        {
            return await _postgreDbContext.transacoes.Where(t => t.PessoaID == ID).ToListAsync();
        }
        public async Task<List<Transacoes?>> GetByCategoriaIDAsync(Guid ID)
        {
            return await _postgreDbContext.transacoes.Where(t => t.CategoriaID == ID).ToListAsync();
        }
    }
}
