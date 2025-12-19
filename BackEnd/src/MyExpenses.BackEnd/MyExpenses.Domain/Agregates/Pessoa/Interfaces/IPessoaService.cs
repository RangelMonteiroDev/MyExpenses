using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyExpenses.Domain.Agregates.Pessoa.Entitys;

namespace MyExpenses.Domain.Agregates.Pessoa.Interfaces
{
    public interface IPessoaService//interface que seria usada na camada de dominio
    {
        Task<Pessoas?> ServiceCreatePessoaAsync(string nome, int idade);
        Task<Pessoas?> ServiceGetByIDAsync(Guid ID);
        Task<List<Pessoas>?> ServiceGetAllPessoasAsync(bool ativo);
        Task<bool> ServiceUpdatePessoaAsync(Guid ID, string nome, int idade);
        Task<bool> ServiceDeletePessoaAsync(Guid ID);
        Task<PessoaReceitaDespesa> ServiceRelatorioReceitaDespesaPorPessoa(bool ativos);
    }
}
