using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MyExpenses.Application.DTOs.Entitys;

namespace MyExpenses.Application.CQRS.Responses.Categorias
{
    public class ResponseListCategoria
    {
        public int HttpStatusCode{get;set;}
        public List<CategoriaDto> Data{get;set;}
        public string Message{get;set;}

        public ResponseListCategoria(List<CategoriaDto> data)
        {
            if (data.Count() != 0)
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