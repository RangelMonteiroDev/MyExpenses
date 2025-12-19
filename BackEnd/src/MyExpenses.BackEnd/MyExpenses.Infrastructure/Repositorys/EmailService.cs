using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MyExpenses.Domain.Comon;

namespace MyExpenses.Infrastructure.Repositorys
{
    //Esse serviço é apenas uma simulação de envio de e-mails.
    public class EmailService : IEmailService
    {   
        private string _email;

        public EmailService()
        {
        }
        public Task EnviarEmailParaFinanceiroAsync(string mensagem)
        {
           _email = mensagem;
           return Task.CompletedTask;
        }

        public Task EnviarEmailParaTimeContasAsync(string mensagem)
        {
            _email = mensagem;
           return Task.CompletedTask;
        }

        public Task EnviarEmailParaTimeRHAsync(string mensagem)
        {
            _email = mensagem;
           return Task.CompletedTask;
        }
    }
}