using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyExpenses.Application.Comon
{  
//Classe base para todos os DTOs da aplicação.

//Foi adotada uma abstração genérica para permitir o uso de responses unificadas
//(ResponseBase / ResponseListBase), reduzindo duplicação de código e simplificando
//a manutenção dos controllers.

//Dados específicos de cada entidade são transportados nas classes derivadas.
    public abstract class DtoBase
    {
        protected DtoBase() { }
    }
}
