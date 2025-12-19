using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MyExpenses.Application.DTOs.Entitys;

namespace MyExpenses.Application.CQRS.Responses.Transactions
{
    public class ResponseListTransactions
    {
        public int HttpStatusCode{get;set;}
        public List<TransactionsDto> Data{get;set;}
        public string Message{get;set;}

        public ResponseListTransactions(List<TransactionsDto> data)
        {
            if (data != null)
            {
                HttpStatusCode = 200;
                Data = data;
            }
            else
            {
                HttpStatusCode = 404;
            }
        }
    }
}