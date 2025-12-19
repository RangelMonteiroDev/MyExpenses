using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MyExpenses.Application.DTOs.Relatorios;

namespace MyExpenses.Application.CQRS.Responses.Relatorios
{
     public class ResponseListRelatorioCategoriaDespesa
    {
        public int HttpStatusCode{get;set;}
        public CategoriaReceitaDespesaDto Data{get;set;}
        public string Message{get;set;}

        public ResponseListRelatorioCategoriaDespesa(CategoriaReceitaDespesaDto data)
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