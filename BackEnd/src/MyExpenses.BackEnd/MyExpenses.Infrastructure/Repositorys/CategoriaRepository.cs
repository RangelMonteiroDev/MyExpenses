using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MyExpenses.Domain.Agregates.Categoria.Entitys;
using MyExpenses.Domain.Agregates.Categoria.Interfaces;
using MyExpenses.Infrastructure.Contexts;
using MyExpenses.Infrastructure.Interfaces;

namespace MyExpenses.Infrastructure.Repositorys
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly IUnityOfWork _unityOfWork;
        private readonly PostgreDbContext _postgreDbContext;

        public CategoriaRepository(IUnityOfWork unityOfWork, PostgreDbContext postgreDbContext)
        {
            _unityOfWork = unityOfWork;
            _postgreDbContext = postgreDbContext;
        }

        public async Task<Categorias?> CreateCategoriaAsync(string descricao, string finalidade)
        {
            try
            {
               await _unityOfWork.BeginTransactionAsync();
               var tipoCategoria = "";

                if (finalidade == "despesa" || finalidade == "Despesa")
                {
                    tipoCategoria = "Despesa";
                }
                else if(finalidade == "Receita" || finalidade == "receita")
                {
                    tipoCategoria = "Receita";
                }
                else
                {
                    tipoCategoria = finalidade;
                }
               var categorias = Categorias.Create(descricao, tipoCategoria);
               await _postgreDbContext.categorias.AddAsync(categorias);
               await _postgreDbContext.SaveChangesAsync();
               await _unityOfWork.CommitAsync();
               return categorias; 
            }
            catch (Exception ex)
            {
               await _unityOfWork.RollBackAsync();
               throw new Exception(ex.Message);
            }
        }

        public async Task<List<Categorias>?> GetAllCategoriasAsync()
        {
            return await _postgreDbContext.categorias.ToListAsync();
        }

        public async Task<Categorias?> GetByIDAsync(Guid ID)
        {
            return await _postgreDbContext.categorias.FindAsync(ID);
        }

        public async Task<bool> UpdateCategoriaAsync(Guid ID, string descricao, string finalidade)
        {
            try
            {
                await _unityOfWork.BeginTransactionAsync();
                
                var tipoCategoria = "";

                if (finalidade == "despesa" || finalidade == "Despesa")
                {
                    tipoCategoria = "Despesa";
                }
                else if(finalidade == "Receita" || finalidade == "receita")
                {
                    tipoCategoria = "Receita";
                }
                else
                {
                    tipoCategoria = finalidade;
                }

                var categorias = await _postgreDbContext.categorias.FindAsync(ID);
                var updates = categorias.UpdateCategorias(descricao, tipoCategoria);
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
