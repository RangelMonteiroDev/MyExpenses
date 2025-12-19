using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using MyExpenses.Application.CQRS.Responses;

namespace MyExpenses.Application.CQRS.Commands.Transactions
{
    public class DeleteTransactionCommand : IRequest<ResponseDelete>
    {
        public Guid PessoaID { get; set; }//Os Dados são deletados com base nos usuários
    }
}
