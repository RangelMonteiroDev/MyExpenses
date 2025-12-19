using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using MyExpenses.Application.Comon;
using MyExpenses.Application.CQRS.Responses;
using MyExpenses.Application.CQRS.Responses.Transactions;
using MyExpenses.Application.DTOs.Entitys;
using MyExpenses.Domain.Agregates.Pessoa.Interfaces;
using MyExpenses.Domain.Agregates.Pessoa.Service;
using MyExpenses.Domain.Agregates.Transacao.Interfaces;

namespace MyExpenses.Application.CQRS.Handlers.Transactions
{
    public class TransactionGetAllHandle : IRequestHandler<TransactionsGetAllQuery, ResponseListTransactions>
    {
        private readonly IMapper _mapper;
        private readonly ITransactionsService _transactionService;

        public TransactionGetAllHandle(IMapper mapper, ITransactionsService pessoaService)
        {
            _mapper = mapper;
            _transactionService = pessoaService;
        }

        public async Task<ResponseListTransactions> Handle(TransactionsGetAllQuery request, CancellationToken cancellationToken)
        {
            var entitysTransactions = await _transactionService.ServiceGetAllTransacoesAsync(request.Ativos);

            var listDTo = new List<TransactionsDto>();

            foreach (var transaction in entitysTransactions)
            {   
                var categoriaDto = new CategoriaDto(transaction.CategoriaID, transaction.Descricao.Value,
                transaction.Tipo.Value);

                var pessoaDto = new PessoaDto(transaction.PessoaID, transaction.Pessoa.Nome.Value, 
                transaction.Pessoa.Idade.Value, transaction.Pessoa.Ativo);    

                listDTo.Add(new TransactionsDto(transaction.TransactionID,
                 transaction.Descricao.Value, transaction.Tipo.Value, transaction.Valor.Value,
                 transaction.CategoriaID, categoriaDto, transaction.PessoaID, pessoaDto ));
            }

            return new ResponseListTransactions(listDTo);


        }
    }
}
