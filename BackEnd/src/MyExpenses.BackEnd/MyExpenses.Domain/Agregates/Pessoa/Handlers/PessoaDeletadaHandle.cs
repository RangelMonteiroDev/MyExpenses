using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using MyExpenses.Domain.Agregates.Pessoa.Events;
using MyExpenses.Domain.Agregates.Transacao.Interfaces;
using MyExpenses.Domain.Comon;

namespace MyExpenses.Domain.Agregates.Pessoa.Handlers
{
    public class PessoaDeletadaHandle : INotificationHandler<PessoaDeletadaEvent>
    {
        private readonly IEmailService _emailService;
        private readonly ITransactionsService _transactionsService;

        public PessoaDeletadaHandle(IEmailService emailService, ITransactionsService transactionsService)
        {
            _emailService = emailService;
            _transactionsService = transactionsService;
        }
        public async Task Handle(PessoaDeletadaEvent notification, CancellationToken cancellationToken)
        {
            var possuiTransacoes = await _transactionsService.ServiceGetByIDAsync(notification.Pessoas.PessoaID);
            if (possuiTransacoes.Count > 0)
            {
                var descricaoEvento = $"A pessoa {notification.Pessoas.Nome} tentou ser deletada, mas possui transações vinculadas.";
                await _emailService.EnviarEmailParaTimeRHAsync(descricaoEvento);
                await _transactionsService.ServiceDeleteTransactionAsync(notification.Pessoas.PessoaID);
            }
            else
            {
                await _emailService.EnviarEmailParaTimeRHAsync(notification.DescricaoDoEvento);
            }
        }
    }
}
