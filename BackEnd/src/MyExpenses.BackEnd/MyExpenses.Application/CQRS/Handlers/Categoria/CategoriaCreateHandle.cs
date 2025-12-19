using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using MyExpenses.Application.CQRS.Commands.Categoria;
using MyExpenses.Application.CQRS.Responses;
using MyExpenses.Application.DTOs.Entitys;
using MyExpenses.Domain.Agregates.Categoria.Interfaces;

namespace MyExpenses.Application.CQRS.Handlers.Categoria
{
    public class CategoriaCreateHandle : IRequestHandler<CreateCategoriaCommand, ResponseCreate>
    {
        private readonly ICategoriaService _categoriaService;
        private readonly IMapper _mapper;
        public CategoriaCreateHandle(ICategoriaService categoriaService, IMapper mapper)
        {
            _categoriaService = categoriaService;
            _mapper = mapper;
        }

        public async Task<ResponseCreate> Handle(CreateCategoriaCommand request, CancellationToken cancellationToken)
        {
            var entityCategoria = await _categoriaService.ServiceCreateCategoriaAsync(request.Descricao, request.Finalidade);

            var entityDTO = new CategoriaDto(
                entityCategoria.CategoriaID,
                entityCategoria.Descricao.Value,
                entityCategoria.Finalidade.Value
            );

            return new ResponseCreate(entityDTO);
        }
    }
}
