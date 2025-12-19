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
{   //Handle, classe que dispara eventos
    public class PessoaDeleteHandle : IRequestHandler<DeletePessoaCommand, ResponseDelete>
    {
        private readonly IPessoaService _pessoaService;
        public PessoaDeleteHandle(IPessoaService pessoaService)
        {
            _pessoaService = pessoaService;
        }
        public async Task<ResponseDelete> Handle(DeletePessoaCommand request, CancellationToken cancellationToken)
        {   
            var deletes = await _pessoaService.ServiceDeletePessoaAsync(request.PessoaDtoID);

            return new ResponseDelete(deletes);
        }
    }
}
