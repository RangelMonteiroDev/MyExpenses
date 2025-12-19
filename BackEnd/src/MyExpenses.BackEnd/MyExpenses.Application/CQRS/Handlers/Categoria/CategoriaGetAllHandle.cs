using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using MyExpenses.Application.Comon;
using MyExpenses.Application.CQRS.Querys.Categoria;
using MyExpenses.Application.CQRS.Responses;
using MyExpenses.Application.CQRS.Responses.Categorias;
using MyExpenses.Application.DTOs.Entitys;
using MyExpenses.Domain.Agregates.Categoria.Interfaces;

namespace MyExpenses.Application.CQRS.Handlers.Categoria
{
    public class CategoriaGetAllHandle : IRequestHandler<CategoriasGetAllQuery, ResponseListCategoria>
    {
        private readonly IMapper _mapper;
        private readonly ICategoriaService _categoriaService;

        public CategoriaGetAllHandle(IMapper mapper, ICategoriaService categoriaService)
        {
            _mapper = mapper;
            _categoriaService = categoriaService;
        }

        public async Task<ResponseListCategoria> Handle(CategoriasGetAllQuery request, CancellationToken cancellationToken)
        {
            var entitysCategorias = await _categoriaService.ServiceGetAllCategoriasAsync();

            var listDto = new List<CategoriaDto>();

            entitysCategorias.ForEach(categoria =>
            {
                var novoDto = new CategoriaDto(
                    categoria.CategoriaID,
                    categoria.Descricao.Value,
                    categoria.Finalidade.Value
                );
                listDto.Add(novoDto);
            });

            return new ResponseListCategoria(listDto);
        }
    }
}
