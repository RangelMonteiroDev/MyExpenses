using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyExpenses.Application.Comon;
using MyExpenses.Application.DTOs.ValueObjects.Categoria;
using MyExpenses.Application.DTOs.ValueObjects.Transaction;

namespace MyExpenses.Application.DTOs.Entitys
{
    public class TransactionsDto : DtoBase
    {
        public Guid TransactionDtoID { get; set; }
        public string Descricao { get; set; }
        public string Tipo { get; set; }
        public decimal Valor { get; set; }
        public Guid CategoriaDtoID { get; set; }
        public CategoriaDto CategoriaDto { get; set; }
        public Guid PessoaDtoID { get; set; }
        public PessoaDto Pessoas { get; set; }

        public TransactionsDto(Guid transactionDtoID, string descricao, string tipoDto, 
            decimal valorDto, Guid categoriaDtoID, CategoriaDto categoriaDto, Guid pessoaDtoID, PessoaDto pessoas)
        {
            TransactionDtoID = transactionDtoID;
            Descricao = descricao;
            Tipo = tipoDto;
            Valor = valorDto;
            CategoriaDtoID = categoriaDtoID;
            CategoriaDto = categoriaDto;
            PessoaDtoID = pessoaDtoID;
            Pessoas = pessoas;
        }
    }
}
