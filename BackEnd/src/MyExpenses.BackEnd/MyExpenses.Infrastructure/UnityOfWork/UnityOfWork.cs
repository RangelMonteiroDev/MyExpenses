using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Storage;
using MyExpenses.Infrastructure.Contexts;
using MyExpenses.Infrastructure.Interfaces;

namespace MyExpenses.Infrastructure.UnityOfWork
{   
    //Implementando interface de controle de transações do Banco
    //Atomicidade
    public class UnityOfWork : IUnityOfWork
    {
        private IDbContextTransaction? _transaction;
        private readonly PostgreDbContext _context;
        public UnityOfWork(PostgreDbContext context)
        {
            _context = context;
        }
        //Inicia transação
        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }
        //Salva as alterações
        public async Task CommitAsync()
        {
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
                await _transaction.DisposeAsync();
            }
        }
        //Cancela
        public async Task RollBackAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
            }
        }
    }
}

