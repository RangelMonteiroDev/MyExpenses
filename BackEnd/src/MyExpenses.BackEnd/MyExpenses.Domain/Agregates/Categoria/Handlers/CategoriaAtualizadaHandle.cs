using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using MyExpenses.Domain.Agregates.Categoria.Events;
using MyExpenses.Domain.Comon;

namespace MyExpenses.Domain.Agregates.Categoria.Handlers
{
    public class CategoriaAtualizadaHandle : INotificationHandler<CategoriaAtualizadaEvent>
    {
        private readonly IEmailService _emailService;

        public CategoriaAtualizadaHandle(IEmailService emailService)
        {
            _emailService = emailService;
        }
        public async Task Handle(CategoriaAtualizadaEvent notification, CancellationToken cancellationToken)
        {
          
            await _emailService.EnviarEmailParaTimeRHAsync(notification.DescricaoDoEvento); 
        }
    }
}
