using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MyExpenses.Application.DTOs.Relatorios;

namespace MyExpenses.Application.CQRS.Responses.Relatorios
{
    public class ResponseListRelatorioPessoaDespesa
    {
        public int HttpStatusCode{get;set;}
        public PessoaReceitaDespesaDto Data{get;set;}
        public string Message{get;set;}

        public ResponseListRelatorioPessoaDespesa(PessoaReceitaDespesaDto data)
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