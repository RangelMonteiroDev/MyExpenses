using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MyExpenses.Application.Comon;

namespace MyExpenses.Application.DTOs.Relatorios
{
    public class CategoriaReceitaDespesaDto : DtoBase
    {
        public List<Guid> CategoriaID { get; set; }
        public List<string> Descricao { get; set; }
        public List<string> Finalidade { get; set; }
        public List<decimal> ReceitaTotal { get; set; }
        public List<decimal> DespesaTotal { get; set; }
        public List<decimal> Saldo { get; set; }

        public CategoriaReceitaDespesaDto(List<Guid> id, List<string> descricao, List<string> finalidade,
            List<decimal> receitaTotal, List<decimal> despesaTotal, List<decimal> saldo)
        {
            CategoriaID = id;
            Descricao = descricao;
            Finalidade = finalidade;
            ReceitaTotal = receitaTotal;
            DespesaTotal = despesaTotal;
            Saldo = saldo;
        }
    }
}