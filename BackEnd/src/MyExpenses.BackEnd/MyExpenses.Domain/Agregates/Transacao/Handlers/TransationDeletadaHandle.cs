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
    public class TransationDeletadaHandle : INotificationHandler<TransactionDeletadaEvent>
    {
        private readonly IEmailService _emailService;

        public TransationDeletadaHandle(IEmailService emailService)
        {
            _emailService = emailService;
        }

        public Task Handle(TransactionDeletadaEvent notification, CancellationToken cancellationToken)
        {
            _emailService.EnviarEmailParaFinanceiroAsync(notification.DescricaoDoEvento);
            return Task.CompletedTask;
        }
    }
}
