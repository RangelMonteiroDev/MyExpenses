using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using MyExpenses.Application.CQRS.Responses;
using MyExpenses.Application.CQRS.Responses.Transactions;
using MyExpenses.Application.DTOs.Entitys;

namespace MyExpenses.Application.CQRS.Commands.Transactions
{
    public class CreateTransactionCommand : IRequest<ResponseCreateTransaction>
    {
        public string Descricao { get; set; }
        public string Tipo { get; set; }
        public decimal Valor { get; set; }
        public Guid CategoriaDtoID { get; set; }
        public CategoriaDto CategoriaDto { get; set; }
        public Guid PessoaDtoID { get; set; }
        public PessoaDto Pessoas { get; set; }

    }
}
