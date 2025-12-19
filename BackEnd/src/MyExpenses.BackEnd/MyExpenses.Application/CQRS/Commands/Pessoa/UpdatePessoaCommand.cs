using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using MyExpenses.Application.CQRS.Responses;

namespace MyExpenses.Application.CQRS.Commands.Pessoa
{
    public class UpdatePessoaCommand : IRequest<ResponseUpdate>
    {
        public Guid PessoaDtoID { get; set; }
        public string Nome { get; set; }
        public int Idade { get; set; }
    }
}
