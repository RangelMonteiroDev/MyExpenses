using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyExpenses.Application.Comon;
using MyExpenses.Application.Comon.GenericResponses;

namespace MyExpenses.Application.CQRS.Responses
{
    public class ResponseCreate : ResponseCreateBase
    {
        public ResponseCreate(DtoBase data) : base(data)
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
