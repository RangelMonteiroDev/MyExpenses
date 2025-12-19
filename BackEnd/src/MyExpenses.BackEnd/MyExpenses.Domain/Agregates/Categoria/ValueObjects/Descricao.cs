using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyExpenses.Domain.Comon;

namespace MyExpenses.Domain.Agregates.Categoria.ValueObjects
{
    public sealed class Descricao
    {
        private string _value;
        public string Value { get { return _value; } }

        private Descricao() { }
        private Descricao(string descricao)
        {

            if (Validations.CheckContainsLetras(descricao))
            {
                _value = descricao;
            }
            else
            {
                throw new DomainException("Essa forma de descricao não condiz com as regras de negócio da aplicação");
            }
        }

        public static Descricao Create(string descricao)
        {
            return new Descricao(descricao);
        }

    }
}
