using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using MyExpenses.Domain.Agregates.Transacao.Events;
using MyExpenses.Domain.Comon;

namespace MyExpenses.Domain.Agregates.Transacao.Handlers
{
    public class TransactionCadastradaHandle : INotificationHandler<TransactionCadastradaEvent>
    {   
        private readonly IEmailService _emailService;
        public TransactionCadastradaHandle(IEmailService emailService)
        {
            _emailService = emailService;
        }
        public Task Handle(TransactionCadastradaEvent notification, CancellationToken cancellationToken)
        {
           _emailService.EnviarEmailParaFinanceiroAsync(notification.DescricaoDoEvento);
           return Task.CompletedTask;
        }
    }
}
