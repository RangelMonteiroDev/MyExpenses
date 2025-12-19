using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using MyExpenses.Application.DTOs.Entitys;

namespace MyExpenses.Application.CQRS.Responses.Pessoas
{
    public class ResponseListPessoa
    {
        public int HttpStatusCode{get;set;}
        public List<PessoaDto> Data{get;set;}
        public string Message{get;set;}

        public ResponseListPessoa(List<PessoaDto> data)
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