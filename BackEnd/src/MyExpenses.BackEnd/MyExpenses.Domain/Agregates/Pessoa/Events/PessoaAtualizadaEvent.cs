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
    //Eventos de dominio
    public class PessoaAtualizadaEvent : IDomainEvent
    {   
        public Guid EventID { get; set; }//<= ID do evento
        public DateTime DataEvent { get; set; }//<= data do evento
        public Pessoas Pessoas { get; set; }//<= dados da entity relacionada ao evento
        public string DescricaoDoEvento { get; set; }//<= descricao do evento;

        public DateTime OccurredOn => throw new NotImplementedException();

        //Construtor para inicializar os valores do evento
        public PessoaAtualizadaEvent(Pessoas pessoas, string description)
        {
            EventID = new Guid();
            DataEvent = new DateTime();
            Pessoas = pessoas;
            DescricaoDoEvento = description;
        }
    }
}
