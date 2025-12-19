using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using MyExpenses.Application.Comon.GenericResponses;
using MyExpenses.Application.CQRS.Responses;
using MyExpenses.Application.CQRS.Responses.Categorias;

namespace MyExpenses.Application.CQRS.Querys.Categoria
{
    public class CategoriasGetAllQuery : IRequest<ResponseListCategoria>
    {
        public bool Ativo { get; set; }
    }
}
