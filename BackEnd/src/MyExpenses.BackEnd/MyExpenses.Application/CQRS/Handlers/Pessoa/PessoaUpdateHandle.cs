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
using MyExpenses.Domain.Agregates.Categoria.Interfaces;
using MyExpenses.Domain.Agregates.Pessoa.Interfaces;

namespace MyExpenses.Application.CQRS.Handlers.Pessoa
{
    public class PessoaUpdateHandle : IRequestHandler<UpdatePessoaCommand, ResponseUpdate>
    {
        private readonly IPessoaService _pessoaService;
        public PessoaUpdateHandle(IPessoaService pessoaService)
        {
            _pessoaService = pessoaService;
        }
        public async Task<ResponseUpdate> Handle(UpdatePessoaCommand request, CancellationToken cancellationToken)
        {
            var updates = await _pessoaService.ServiceUpdatePessoaAsync(request.PessoaDtoID, request.Nome, request.Idade);

            return new ResponseUpdate(updates);
        }
    }
}
