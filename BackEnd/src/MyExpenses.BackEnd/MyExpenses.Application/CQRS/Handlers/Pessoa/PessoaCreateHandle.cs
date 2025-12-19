using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using MyExpenses.Application.CQRS.Commands.Categoria;
using MyExpenses.Application.CQRS.Commands.Pessoa;
using MyExpenses.Application.CQRS.Responses;
using MyExpenses.Application.DTOs.Entitys;
using MyExpenses.Domain.Agregates.Categoria.Interfaces;
using MyExpenses.Domain.Agregates.Pessoa.Interfaces;

namespace MyExpenses.Application.CQRS.Handlers.Pessoa
{
    public class CategoriaPessoaHandle : IRequestHandler<CreatePessoaCommand, ResponseCreate>
    {
        private readonly IPessoaService _pessoaService;
        private readonly IMapper _mapper;
        public CategoriaPessoaHandle(IPessoaService pessoaService, IMapper mapper)
        {
            _pessoaService = pessoaService;
            _mapper = mapper;
        }

        public async Task<ResponseCreate> Handle(CreatePessoaCommand request, CancellationToken cancellationToken)
        {
            var entityPessoa = await _pessoaService.ServiceCreatePessoaAsync(request.Nome, request.Idade);

            var entityDTO = new PessoaDto(
                entityPessoa.PessoaID,
                entityPessoa.Nome.Value,
                entityPessoa.Idade.Value,
                entityPessoa.Ativo
            );

            return new ResponseCreate(entityDTO);
        }
    }
}
