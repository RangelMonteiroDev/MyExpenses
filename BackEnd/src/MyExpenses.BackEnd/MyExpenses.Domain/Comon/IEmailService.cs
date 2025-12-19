using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyExpenses.Domain.Comon
{   
    //Interface que simula envios de email
    public interface IEmailService
    {
        Task EnviarEmailParaTimeRHAsync(string mensagem);
        Task EnviarEmailParaTimeContasAsync(string mensagem);
        Task EnviarEmailParaFinanceiroAsync(string mensagem);
    }
}
