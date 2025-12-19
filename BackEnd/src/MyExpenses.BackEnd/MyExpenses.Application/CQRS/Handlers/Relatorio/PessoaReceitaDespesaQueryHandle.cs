using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using MyExpenses.Application.Comon;
using MyExpenses.Application.CQRS.Querys.Relatorios;
using MyExpenses.Application.CQRS.Responses;
using MyExpenses.Application.CQRS.Responses.Categorias;
using MyExpenses.Application.CQRS.Responses.Relatorios;
using MyExpenses.Application.DTOs.Relatorios;
using MyExpenses.Domain.Agregates.Pessoa.Interfaces;

namespace MyExpenses.Application.CQRS.Handlers.Relatorio
{
    public class PessoaReceitaDespesaQueryHandle : IRequestHandler<PessoaReceitaDespesaQuery, ResponseListRelatorioPessoaDespesa>
    {
        private readonly IMapper _mapper;
        private readonly IPessoaService _pessoaService;

        public PessoaReceitaDespesaQueryHandle(IMapper mapper, IPessoaService pessoaService)
        {
            _mapper = mapper;
            _pessoaService = pessoaService;
        }

        public async Task<ResponseListRelatorioPessoaDespesa> Handle(PessoaReceitaDespesaQuery request, CancellationToken cancellationToken)
        {
            var relatorioPessoasDespesas = await _pessoaService.ServiceRelatorioReceitaDespesaPorPessoa(request.Ativos);

            List<Guid> pessoaIDs = new List<Guid>();
            List<string> nomeList = new List<string>();
            List<int> idadeList = new List<int>();
            List<decimal> receitaTotalList = new List<decimal>();
            List<decimal> despesaTotalList = new List<decimal>();
            List<decimal> saldoList = new List<decimal>();

            for (var i = 0; i < relatorioPessoasDespesas.PessoaID.Count(); i++)
            {
                pessoaIDs.Add(relatorioPessoasDespesas.PessoaID[i]);
                nomeList.Add(relatorioPessoasDespesas.Nome[i]);
                idadeList.Add(relatorioPessoasDespesas.Idade[i]);
                receitaTotalList.Add(relatorioPessoasDespesas.ReceitaTotal[i]);
                despesaTotalList.Add(relatorioPessoasDespesas.DespesaTotal[i]);
                saldoList.Add(relatorioPessoasDespesas.Saldo[i]);
            }

            var entityDTO = new PessoaReceitaDespesaDto(pessoaIDs, nomeList, idadeList, receitaTotalList, despesaTotalList, saldoList);

            return new ResponseListRelatorioPessoaDespesa(entityDTO);
        }
    }
}
