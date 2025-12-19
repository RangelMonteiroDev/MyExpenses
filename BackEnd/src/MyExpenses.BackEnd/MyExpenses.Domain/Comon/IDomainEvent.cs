using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;

namespace MyExpenses.Domain.Comon
{ 
  //Classe base de eventos
  public interface IDomainEvent : INotification
    {
        DateTime OccurredOn { get; }
    }
}