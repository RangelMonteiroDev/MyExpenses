using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyExpenses.Domain.Agregates.Categoria.Entitys;
using MyExpenses.Domain.Agregates.Pessoa.Entitys;

namespace MyExpenses.Domain.Agregates.Categoria.Interfaces
{
    public interface ICategoriaRepository
    {
        Task<Categorias?> CreateCategoriaAsync(string descricao, string finalidade);
        Task<Categorias?> GetByIDAsync(Guid ID);
        Task<List<Categorias>?> GetAllCategoriasAsync();
        Task<bool> UpdateCategoriaAsync(Guid ID, string descricao, string finalidade);
    }
}
