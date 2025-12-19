using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MyExpenses.Domain.Agregates.Categoria.Entitys;
using MyExpenses.Domain.Agregates.Categoria.ValueObjects;
using MyExpenses.Domain.Agregates.Pessoa.Entitys;
using MyExpenses.Domain.Agregates.Pessoa.Interfaces;
using MyExpenses.Infrastructure.Contexts;
using MyExpenses.Infrastructure.Interfaces;

namespace MyExpenses.Infrastructure.Repositorys
{
    public class PessoaRepository : IPessoaRepository
    {
        private readonly IUnityOfWork _unityOfWork;
        private readonly PostgreDbContext _postgreDbContext;

        public PessoaRepository(IUnityOfWork unityOfWork, PostgreDbContext postgreDbContext)
        {
            _unityOfWork = unityOfWork;
            _postgreDbContext = postgreDbContext;
        }
        public async Task<Pessoas?> CreatePessoaAsync(string nome, int idade)
        {
            try //Tenta enviar dados e salvar, caso acontessa falha => RollBackAsync
            {
                await _unityOfWork.BeginTransactionAsync();
                var pessoa = Pessoas.Create(nome, idade);
                await _postgreDbContext.pessoas.AddAsync(pessoa);
                await _postgreDbContext.SaveChangesAsync();
                await _unityOfWork.CommitAsync();
                return pessoa;

            }
            catch (Exception ex)
            {
                await _unityOfWork.RollBackAsync();
                throw new Exception(ex.Message);
            }
        }

        public async Task<bool> DeletePessoaAsync(Guid ID)
        {
            try
            {   //Tenta enviar dados e salvar, caso acontessa falha => RollBackAsync
                await _unityOfWork.BeginTransactionAsync();
                var pessoa = await _postgreDbContext.pessoas.FirstOrDefaultAsync(p => p.PessoaID == ID);
                 if (pessoa == null)
                    throw new Exception("Pessoa não encontrada por esse ID" + ID);
                var deletes = pessoa.DeletePessoa();
                await _unityOfWork.CommitAsync();
                await _postgreDbContext.SaveChangesAsync();
                return deletes;
            }
            catch (Exception ex)
            {
                await _unityOfWork.RollBackAsync();
                throw new Exception(ex.Message);
            }
        }

        public async Task<List<Pessoas>?> GetAllPessoasAsync(bool ativo)
        {
            return await _postgreDbContext.pessoas.Where(p => p.Ativo == true).ToListAsync();
        }

        public async Task<Pessoas?> GetByIDAsync(Guid ID)
        {
            return await _postgreDbContext.pessoas.FindAsync(ID);
        }

        public async Task<bool> UpdatePessoaAsync(Guid ID, string nome, int idade)
        {
            try
            {   //Tenta enviar dados e salvar, caso acontessa falha => RollBackAsync
                await _unityOfWork.BeginTransactionAsync();
                var pessoas = await _postgreDbContext.pessoas.FindAsync(ID);
                var updates = pessoas.UpdatePessoa(nome, idade);
                await _postgreDbContext.SaveChangesAsync();
                await _unityOfWork.CommitAsync();
                return updates;
            }
            catch (Exception ex)
            {
                await _unityOfWork.RollBackAsync();
                throw new Exception(ex.Message);
                throw;
            }
        }
    }
}
