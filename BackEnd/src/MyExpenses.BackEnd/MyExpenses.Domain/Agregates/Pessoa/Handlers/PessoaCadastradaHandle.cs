using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using MyExpenses.Domain.Agregates.Pessoa.Events;
using MyExpenses.Domain.Comon;

namespace MyExpenses.Domain.Agregates.Pessoa.Handlers
{
    public class PessoaCadastradaHandle : INotificationHandler<PessoaCadastradaEvent>
    {
        private readonly IEmailService _emailService;

        public PessoaCadastradaHandle(IEmailService emailService)
        {
            _emailService = emailService;
        }
        public Task Handle(PessoaCadastradaEvent notification, CancellationToken cancellationToken)
        {
           _emailService.EnviarEmailParaTimeRHAsync(notification.DescricaoDoEvento);
           return Task.CompletedTask;
        }
    }
}
