using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyExpenses.Domain.Agregates.Categoria.Entitys;

namespace MyExpenses.Domain.Agregates.Categoria.Interfaces
{
    public interface ICategoriaService
    {
        Task<Categorias?> ServiceCreateCategoriaAsync(string descricao, string finalidade);
        Task<Categorias?> ServiceGetByIDAsync(Guid ID);
        Task<List<Categorias>?> ServiceGetAllCategoriasAsync();
        Task<bool> ServiceUpdateCategoriaAsync(Guid ID, string descricao, string finalidade);
        Task<CategoriaReceitaDespesa> ServiceRelatorioReceitaDespesaPorCategoria();
    }
}
