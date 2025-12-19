using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using MyExpenses.Application.CQRS.Responses;
using MyExpenses.Application.CQRS.Responses.Relatorios;

namespace MyExpenses.Application.CQRS.Querys.Relatorios
{
    public class PessoaReceitaDespesaQuery : IRequest<ResponseListRelatorioPessoaDespesa>
    {
        public bool Ativos { get; set; }
    }
}
