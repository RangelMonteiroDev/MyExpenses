using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using MyExpenses.Domain.Agregates.Pessoa.Entitys;
using MyExpenses.Domain.Comon;

namespace MyExpenses.Domain.Agregates.Pessoa.Events
{
    public class PessoaDeletadaEvent : IDomainEvent
    {
        public Guid EventID { get; set; }
        public DateTime DataEvent { get; set; }
        public Pessoas Pessoas { get; set; }
        public string DescricaoDoEvento { get; set; }

        public DateTime OccurredOn => throw new NotImplementedException();

        public PessoaDeletadaEvent(Pessoas pessoas, string description)
        {
            EventID = new Guid();
            DataEvent = new DateTime();
            Pessoas = pessoas;
            DescricaoDoEvento = description;
        }
    }
}
