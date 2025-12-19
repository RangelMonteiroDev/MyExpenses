using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyExpenses.Application.Comon.GenericResponses;

namespace MyExpenses.Application.CQRS.Responses
{
    public class ResponseUpdate : ResponseUpdateBase
    {
        public ResponseUpdate(bool updates) : base(updates)
        {
            if (updates)
            {
                HttpStatusCode = 200;
                Message = "Dados atualizados com sucesso!";
            }
            else
            {
                HttpStatusCode = 400;
                Message = "Erro: Falha ao atualizar os dados!";
            }
        }
    }
}
