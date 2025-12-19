using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using MyExpenses.Application.CQRS.Querys.Categoria;
using MyExpenses.Application.CQRS.Responses;
using MyExpenses.Application.CQRS.Responses.Categorias;
using MyExpenses.Application.DTOs.Entitys;
using MyExpenses.Domain.Agregates.Categoria.Interfaces;

namespace MyExpenses.Application.CQRS.Handlers.Categoria
{
    public class CategoriaGetByIDHandle : IRequestHandler<CategoriaGetByIDQuery, ResponseGetByIDCategoria>
    {
        private readonly IMapper _mapper;
        private readonly ICategoriaService _categoriaService;

        public CategoriaGetByIDHandle(IMapper mapper, ICategoriaService categoriaService)
        {
            _mapper = mapper;
            _categoriaService = categoriaService;
        }
        public async Task<ResponseGetByIDCategoria> Handle(CategoriaGetByIDQuery request, CancellationToken cancellationToken)
        {
            var entityCategoria = await _categoriaService.ServiceGetByIDAsync(request.CategoriaDtoID);
            var entityDTO =  new CategoriaDto(entityCategoria.CategoriaID, 
            entityCategoria.Descricao.Value, entityCategoria.Finalidade.Value);

            return new ResponseGetByIDCategoria(entityDTO);
        }
    }
}
