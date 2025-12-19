using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using MyExpenses.Application.CQRS.Querys.Relatorios;
using MyExpenses.Application.CQRS.Responses.Relatorios;
using MyExpenses.Application.DTOs.Relatorios;
using MyExpenses.Domain.Agregates.Categoria.Interfaces;

namespace MyExpenses.Application.CQRS.Handlers.Relatorio
{
    public class CategoriaReceitaDespesaQueryHandle : IRequestHandler<CategoriaReceitaDespesaQuery, ResponseListRelatorioCategoriaDespesa>
    {
        private readonly IMapper _mapper;
        private readonly ICategoriaService _categoriaService;

        public CategoriaReceitaDespesaQueryHandle(IMapper mapper, ICategoriaService categoriaService)
        {
            _mapper = mapper;
            _categoriaService = categoriaService;
        }

        public async Task<ResponseListRelatorioCategoriaDespesa> Handle(CategoriaReceitaDespesaQuery request, CancellationToken cancellationToken)
        {
            var relatorioCategoriaDespesas = await _categoriaService.ServiceRelatorioReceitaDespesaPorCategoria();

            List<Guid> categoriasIDs = new List<Guid>();
            List<string> descricaoList = new List<string>();
            List<string> finalidadeList = new List<string>();
            List<decimal> receitaTotalList = new List<decimal>();
            List<decimal> despesaTotalList = new List<decimal>();
            List<decimal> saldoList = new List<decimal>();

            for (var i = 0; i < relatorioCategoriaDespesas.CategoriaID.Count(); i++)
            {
                categoriasIDs.Add(relatorioCategoriaDespesas.CategoriaID[i]);
                descricaoList.Add(relatorioCategoriaDespesas.Descricao[i]);
                finalidadeList.Add(relatorioCategoriaDespesas.Finalidade[i]);
                receitaTotalList.Add(relatorioCategoriaDespesas.ReceitaTotal[i]);
                despesaTotalList.Add(relatorioCategoriaDespesas.DespesaTotal[i]);
                saldoList.Add(relatorioCategoriaDespesas.Saldo[i]);
            }

            var entityDTO = new CategoriaReceitaDespesaDto(categoriasIDs, descricaoList, finalidadeList, receitaTotalList, despesaTotalList, saldoList);

            return new ResponseListRelatorioCategoriaDespesa(entityDTO);
        }
    }
}