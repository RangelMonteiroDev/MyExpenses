using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using MyExpenses.Application.CQRS.Commands.Categoria;
using MyExpenses.Application.CQRS.Responses;
using MyExpenses.Domain.Agregates.Categoria.Interfaces;

namespace MyExpenses.Application.CQRS.Handlers.Categoria
{
    public class CategoriaUpdateHandle : IRequestHandler<UpdateCategoriaCommand, ResponseUpdate>
    {
        private readonly ICategoriaService _categoriaService;
        public CategoriaUpdateHandle(IMapper mapper, ICategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }
        public async Task<ResponseUpdate> Handle(UpdateCategoriaCommand request, CancellationToken cancellationToken)
        {
            var updates = await _categoriaService.ServiceUpdateCategoriaAsync(request.CategoriaID, request.Descricao, request.Finalidade);

            return new ResponseUpdate(updates);
        }
    }
}
