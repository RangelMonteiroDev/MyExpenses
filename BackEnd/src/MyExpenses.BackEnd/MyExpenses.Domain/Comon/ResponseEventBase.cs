using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyExpenses.Domain.Comon
{   
    //Classe abstrata que Será herdada pelas classes de Respostas de Eventos
    public abstract class ResponseEventBase
    {   
        //Encapsulamento
        private Guid _responseEventID;
        private DateTime _dateTimeResponseEvent;

        //Exibindo atributos apenas para leitura
        public Guid ResponseEventID { get { return  _responseEventID; } }
        public DateTime DateTimeResponse { get { return _dateTimeResponseEvent; } }


        //Construtor vazio que inicializa as propriedades da Classe
        public ResponseEventBase()
        {
            _responseEventID = Guid.NewGuid();
            _dateTimeResponseEvent = DateTime.Now;
        }
    }
}
