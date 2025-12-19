using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using MyExpenses.Application.CQRS.Commands.Transactions;
using MyExpenses.Application.CQRS.Responses;
using MyExpenses.Application.CQRS.Responses.Transactions;
using MyExpenses.Application.DTOs.Entitys;
using MyExpenses.Domain.Agregates.Categoria.Interfaces;
using MyExpenses.Domain.Agregates.Pessoa.Interfaces;
using MyExpenses.Domain.Agregates.Transacao.Interfaces;

namespace MyExpenses.Application.CQRS.Handlers.Transactions
{
    public class TransactionCreateHandle : IRequestHandler<CreateTransactionCommand, ResponseCreateTransaction>
    {
        private readonly IMapper _mapper;
        private readonly IPessoaService _pessoaService;
        private readonly ICategoriaService _categoriaService;
        private readonly ITransactionsService _transactionsService;

        public TransactionCreateHandle(IMapper mapper, IPessoaService pessoaService, ICategoriaService categoriaService, ITransactionsService transactionsService)
        {
            _mapper = mapper;
            _pessoaService = pessoaService;
            _categoriaService = categoriaService;
            _transactionsService = transactionsService;
        }

        public async Task<ResponseCreateTransaction> Handle(CreateTransactionCommand request, CancellationToken cancellationToken)
        {
            var pessoa = await _pessoaService.ServiceGetByIDAsync(request.PessoaDtoID);
            var categoria = await _categoriaService.ServiceGetByIDAsync(request.CategoriaDtoID);
            var entityTransaction = await _transactionsService.ServiceCreateTransactionAsync(request.Descricao,
                request.Valor, request.Tipo, request.CategoriaDtoID, categoria, request.PessoaDtoID, pessoa);

            var categoriaDto = new CategoriaDto(entityTransaction.CategoriaID, entityTransaction.Descricao.Value,
                entityTransaction.Tipo.Value);

            var pessoaDto = new PessoaDto(entityTransaction.PessoaID, entityTransaction.Pessoa.Nome.Value, 
                entityTransaction.Pessoa.Idade.Value, entityTransaction.Pessoa.Ativo);

            var transactionDto = new TransactionsDto(entityTransaction.TransactionID,
                 entityTransaction.Descricao.Value, entityTransaction.Tipo.Value, entityTransaction.Valor.Value,
                 entityTransaction.CategoriaID, categoriaDto, entityTransaction.PessoaID, pessoaDto );
                 

            return new ResponseCreateTransaction(transactionDto);
        }
    }
}
