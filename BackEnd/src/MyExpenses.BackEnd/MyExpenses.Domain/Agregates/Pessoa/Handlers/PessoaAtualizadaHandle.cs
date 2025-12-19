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
    //Evento é chamado por essa classe
    public class PessoaAtualizadaHandle : INotificationHandler<PessoaAtualizadaEvent>
    {   
        private readonly IEmailService _emailService;

        public PessoaAtualizadaHandle(IEmailService emailService)
        {
            _emailService = emailService;
        }

        public Task Handle(PessoaAtualizadaEvent notification, CancellationToken cancellationToken)
        {
           _emailService.EnviarEmailParaTimeRHAsync(notification.DescricaoDoEvento);
           return Task.CompletedTask;//Simulação de envio de email como reação ao evento
        }
    }
}
