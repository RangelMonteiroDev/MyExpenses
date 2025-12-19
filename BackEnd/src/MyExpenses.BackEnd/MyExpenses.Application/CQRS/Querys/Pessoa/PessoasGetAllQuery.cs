using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using MyExpenses.Application.Comon.GenericResponses;
using MyExpenses.Application.CQRS.Responses;
using MyExpenses.Application.CQRS.Responses.Pessoas;

namespace MyExpenses.Application.CQRS.Querys.Pessoa
{
    public class PessoasGetAllQuery : IRequest<ResponseListPessoa>
    {
        public bool Ativo{get;set;}
    }
}
