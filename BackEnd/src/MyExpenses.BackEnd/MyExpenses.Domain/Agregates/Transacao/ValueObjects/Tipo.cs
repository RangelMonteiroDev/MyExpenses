using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyExpenses.Domain.Comon;

namespace MyExpenses.Domain.Agregates.Transacao.ValueObjects
{
    public sealed class Tipo
    {
        private string _value;
        public string Value { get { return _value; } }

        private Tipo()
        {

        }
        private Tipo(string tipo) {

            if (tipo == "receita" || tipo == "Receita") 
            {
                _value = "Receita";
            }
            else if (tipo == "despesa" || tipo == "Despesa")
            {
                _value = "Despesa";
            }
            else
            {
                throw new DomainException("Esse tipo de transacao não condiz com a regra de negócios da alicação");
            }
        }

        public static Tipo Create(string tipo)
        {
            return new Tipo(tipo);
        }
    }
}
