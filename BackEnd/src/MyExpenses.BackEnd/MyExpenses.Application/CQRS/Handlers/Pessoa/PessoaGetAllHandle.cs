using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using MyExpenses.Application.Comon;
using MyExpenses.Application.CQRS.Querys.Categoria;
using MyExpenses.Application.CQRS.Querys.Pessoa;
using MyExpenses.Application.CQRS.Responses;
using MyExpenses.Application.CQRS.Responses.Pessoas;
using MyExpenses.Application.DTOs.Entitys;
using MyExpenses.Domain.Agregates.Categoria.Interfaces;
using MyExpenses.Domain.Agregates.Pessoa.Interfaces;

namespace MyExpenses.Application.CQRS.Handlers.Pessoa
{
    public class PessoaGetAllHandle : IRequestHandler<PessoasGetAllQuery, ResponseListPessoa>
    {
        private readonly IMapper _mapper;
        private readonly IPessoaService _pessoaService;

        public PessoaGetAllHandle(IMapper mapper, IPessoaService pessoaService)
        {
            _mapper = mapper;
            _pessoaService = pessoaService;
        }

        public async Task<ResponseListPessoa> Handle(PessoasGetAllQuery request, CancellationToken cancellationToken)
        {
            var entitysPessoas = await _pessoaService.ServiceGetAllPessoasAsync(request.Ativo);

            var listDTo = new List<PessoaDto>();

            foreach (var pessoa in entitysPessoas)
            {
                var pessoaDto = new PessoaDto(
                    pessoa.PessoaID,
                    pessoa.Nome.Value,
                    pessoa.Idade.Value,
                    pessoa.Ativo
                );

                listDTo.Add(pessoaDto);
            }

            return new ResponseListPessoa(listDTo);
        }
    }
}
