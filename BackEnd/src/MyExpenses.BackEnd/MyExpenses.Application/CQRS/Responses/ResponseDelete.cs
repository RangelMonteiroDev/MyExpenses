using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyExpenses.Application.Comon;
using MyExpenses.Application.Comon.GenericResponses;

namespace MyExpenses.Application.CQRS.Responses
{
    public class ResponseDelete : ResponseDeleteBase
    {
        public ResponseDelete(bool deletes) : base(deletes)
        {
            if (deletes)
            {
                HttpStatusCode = 200;
                Message = "Dados deletados com sucesso!";
            }
            else
            {
                HttpStatusCode = 400;
                Message = "Erro ao deletar os dados!";
            }
        }
    }
}
