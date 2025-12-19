using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MyExpenses.Application.DTOs.Entitys;

namespace MyExpenses.Application.CQRS.Responses.Pessoas
{
    public class ResponseGetByIDPessoa
    {   
        public int HttpStatusCode{get;set;}
        public PessoaDto Data {get;set;}
        public string Message {get;set;}
        public ResponseGetByIDPessoa(PessoaDto data) 
        {
            if (data != null)
            {
                HttpStatusCode = 200;
                Data = data;
            }
            else
            {
                HttpStatusCode = 404;
                Message = "Erro: Dados não encontrados";
            }
        }
    }
}