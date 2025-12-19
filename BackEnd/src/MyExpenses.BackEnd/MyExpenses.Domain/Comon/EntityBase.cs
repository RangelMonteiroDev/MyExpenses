using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace MyExpenses.Domain.Comon
{   
    //Classe abstrata que servirá de base para todas as entidades
    public abstract class EntityBase
    {   
        //Lista de Eventos de Dominio privada, essa lista recebe os eventos de Dominio dessa Classe
        private readonly List<IDomainEvent> _domainEvents = new();
        public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents;
        protected void AddDomainEvent(IDomainEvent eventItem)
            => _domainEvents.Add(eventItem);
        public void ClearDomainEvents()
            => _domainEvents.Clear();

        //Como foi aplicado o Encapsulamento só será possível alterar a Lista de Eventos através de métodos da Classe
    }
}
