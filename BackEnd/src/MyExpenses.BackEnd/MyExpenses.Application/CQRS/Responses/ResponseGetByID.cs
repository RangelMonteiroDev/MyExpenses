using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyExpenses.Application.Comon;
using MyExpenses.Application.Comon.GenericResponses;

namespace MyExpenses.Application.CQRS.Responses
{
    public class ResponseGetByID : ResponseGetByIDBase
    {
        public ResponseGetByID(DtoBase data) : base(data)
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
