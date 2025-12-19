using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using MyExpenses.Application.CQRS.Responses;

namespace MyExpenses.Application.CQRS.Commands.Categoria
{
    public class UpdateCategoriaCommand : IRequest<ResponseUpdate>
    {
        public Guid CategoriaID { get; set; }
        public string Descricao { get; set; }
        public string Finalidade { get; set; }
    }
}
