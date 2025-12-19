using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using MyExpenses.Application.CQRS.Responses;
using MyExpenses.Application.CQRS.Responses.Pessoas;

namespace MyExpenses.Application.CQRS.Querys.Pessoa
{
    public class PessoaGetByIDQuery : IRequest<ResponseGetByIDPessoa>
    {
        public Guid PessoaDtoID { get; set; }
    }
}
