using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using MyExpenses.Domain.Agregates.Categoria.Entitys;
using MyExpenses.Domain.Agregates.Pessoa.Entitys;
using MyExpenses.Domain.Comon;

namespace MyExpenses.Domain.Agregates.Categoria.Events
{
    public class CategoriaAtualizadaEvent : IDomainEvent
    {
        public Guid EventID { get; set; }
        public DateTime DataEvent { get; set; }
        public Categorias Categorias { get; set; }
        public string DescricaoDoEvento { get; set; }

        public DateTime OccurredOn => throw new NotImplementedException();

        public CategoriaAtualizadaEvent(Categorias categorias, string description)
        {
            EventID = new Guid();
            DataEvent = new DateTime();
            Categorias = categorias;
            DescricaoDoEvento = description;
        }
    }
}
