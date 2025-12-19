using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyExpenses.Domain.Agregates.Pessoa.Entitys;

namespace MyExpenses.Domain.Agregates.Pessoa.Interfaces
{
    public interface IPessoaRepository//interface que será usada na camada de infraestrutura
    {
        Task<Pessoas?> CreatePessoaAsync(string nome, int idade);
        Task<Pessoas?> GetByIDAsync(Guid ID);
        Task<List<Pessoas>?> GetAllPessoasAsync(bool ativo);
        Task<bool> UpdatePessoaAsync(Guid ID, string nome, int idade);
        Task<bool> DeletePessoaAsync(Guid ID);
    }
}
