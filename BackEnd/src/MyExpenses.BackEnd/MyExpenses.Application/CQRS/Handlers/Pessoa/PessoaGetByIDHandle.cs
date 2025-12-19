using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using MyExpenses.Application.CQRS.Querys.Categoria;
using MyExpenses.Application.CQRS.Querys.Pessoa;
using MyExpenses.Application.CQRS.Responses;
using MyExpenses.Application.CQRS.Responses.Pessoas;
using MyExpenses.Application.DTOs.Entitys;
using MyExpenses.Domain.Agregates.Categoria.Interfaces;
using MyExpenses.Domain.Agregates.Pessoa.Interfaces;

namespace MyExpenses.Application.CQRS.Handlers.Pessoa
{
    public class PessoaGetByIDHandle : IRequestHandler<PessoaGetByIDQuery, ResponseGetByIDPessoa>
    {
        private readonly IMapper _mapper;
        private readonly IPessoaService _pessoaService;

        public PessoaGetByIDHandle(IMapper mapper, IPessoaService pessoaService)
        {
            _mapper = mapper;
            _pessoaService = pessoaService;
        }
        public async Task<ResponseGetByIDPessoa> Handle(PessoaGetByIDQuery request, CancellationToken cancellationToken)
        {
            var entityPessoa = await _pessoaService.ServiceGetByIDAsync(request.PessoaDtoID);
            var entityDTO = new PessoaDto(entityPessoa.PessoaID, entityPessoa.Nome.Value, entityPessoa.Idade.Value, entityPessoa.Ativo);

            return new ResponseGetByIDPessoa(entityDTO);
        }
    }
}
