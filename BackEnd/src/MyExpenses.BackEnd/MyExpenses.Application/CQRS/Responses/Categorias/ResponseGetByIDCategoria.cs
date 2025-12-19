using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MyExpenses.Application.DTOs.Entitys;

namespace MyExpenses.Application.CQRS.Responses.Categorias
{
    public class ResponseGetByIDCategoria
    {
        public int HttpStatusCode{get;set;}
        public CategoriaDto Data {get;set;}
        public string Message {get;set;}
        public ResponseGetByIDCategoria(CategoriaDto data) 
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