using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyExpenses.Domain.Comon;

namespace MyExpenses.Domain.Agregates.Pessoa.ValueObjects
{
    public sealed class Nome
    {
        private string _value;
        public string Value { get { return _value; } }

        private Nome()
        {

        }
        private Nome(string nome) {

            if (!Validations.CheckContainsCarcteresEspeciais(nome) && !Validations.CheckContainsNumeros(nome))
            {
                _value = nome;
            }
            else
            {
                throw new DomainException("Error: Esse Nome não segue as regras de negócio da Aplicação!");
            }
        }

        public static Nome Create(string nome)
        {
            return new Nome(nome);
        }
    }
}
