using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using MyExpenses.Domain.Agregates.Categoria.Entitys;
using MyExpenses.Domain.Agregates.Transacao.Entitys;
using MyExpenses.Domain.Comon;

namespace MyExpenses.Domain.Agregates.Transacao.Events
{
    public class TransactionCadastradaEvent : IDomainEvent
    {
        public Guid EventID { get; set; }
        public DateTime DataEvent { get; set; }
        public Transacoes Transacoes { get; set; }
        public string DescricaoDoEvento { get; set; }

        public DateTime OccurredOn => throw new NotImplementedException();

        public TransactionCadastradaEvent(Transacoes transacoes, string description)
        {
            EventID = new Guid();
            DataEvent = new DateTime();
            Transacoes = transacoes;
            DescricaoDoEvento = description;
        }
    }
}
