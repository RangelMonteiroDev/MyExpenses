using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using MyExpenses.Application.CQRS.Responses;
using MyExpenses.Application.CQRS.Responses.Transactions;

namespace MyExpenses.Application.CQRS.Handlers.Transactions
{
    public class TransactionsGetAllQuery : IRequest<ResponseListTransactions>
    {
        public bool Ativos { get; set; }
    }
}
