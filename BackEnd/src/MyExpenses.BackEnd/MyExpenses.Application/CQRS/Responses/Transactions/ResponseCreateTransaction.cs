using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MyExpenses.Application.DTOs.Entitys;

namespace MyExpenses.Application.CQRS.Responses.Transactions
{
    public class ResponseCreateTransaction
    {   
        public int HttpStatusCode{get;set;}
        public TransactionsDto Data{get;set;}
        public string Message{get;set;}

        public ResponseCreateTransaction(TransactionsDto data) 
        {
            if (data != null)
            {
                HttpStatusCode = 201;
                Data = data;
                Message = "Dados criados com sucesso!";
            }
            else
            {
                HttpStatusCode = 400;
                Message = "Dados criados com sucesso!";
            }
      
    }
  }
}