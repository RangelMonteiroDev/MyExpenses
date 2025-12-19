using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyExpenses.Application.Comon;

namespace MyExpenses.Application.DTOs.Relatorios
{
    public class PessoaReceitaDespesaDto : DtoBase
    {
        public List<Guid> PessoaID { get; set; }
        public List<string> Nome { get; set; }
        public List<int> Idade { get; set; }
        public List<decimal> ReceitaTotal { get; set; }
        public List<decimal> DespesaTotal { get; set; }
        public List<decimal> Saldo { get; set; }

        public PessoaReceitaDespesaDto(List<Guid> id, List<string> nome, List<int> idade,
            List<decimal> receitaTotal, List<decimal> despesaTotal, List<decimal> saldo)
        {
            PessoaID = id;
            Nome = nome;
            Idade = idade;
            ReceitaTotal = receitaTotal;
            DespesaTotal = despesaTotal;
            Saldo = saldo;
        }
    }
}
