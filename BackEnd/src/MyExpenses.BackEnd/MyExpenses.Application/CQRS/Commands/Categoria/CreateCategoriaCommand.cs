using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using MyExpenses.Application.CQRS.Responses;

namespace MyExpenses.Application.CQRS.Commands.Categoria
{
    public class CreateCategoriaCommand : IRequest<ResponseCreate>
    {
        public string Descricao { get; set; }
        public string Finalidade { get; set; }
    }
}
