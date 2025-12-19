using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyExpenses.Domain.Comon;

namespace MyExpenses.Domain.Agregates.Transacao.ValueObjects
{
    public sealed class Valor
    {
        private decimal _value;
        public  decimal Value { get { return _value; } }

        private Valor()
        {

        }
        private Valor(decimal valor) {

            if ((int)valor <= 0)
            {
                throw new DomainException("Error: valores negativos ou invalidos não são permitidos");
            }

            _value = valor;
        }

        public static Valor Create(decimal valor)
        {
            return new Valor(valor);
        }


    }
}
