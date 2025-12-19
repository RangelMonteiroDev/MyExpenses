using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;
using MyExpenses.Application.CQRS.Responses.Relatorios;

namespace MyExpenses.Application.CQRS.Querys.Relatorios
{
    public class CategoriaReceitaDespesaQuery : IRequest<ResponseListRelatorioCategoriaDespesa>
    {
        public bool Ativos { get; set; }
    }
}