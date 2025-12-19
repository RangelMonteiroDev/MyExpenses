using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyExpenses.Domain.Comon;

namespace MyExpenses.Domain.Agregates.Categoria.ValueObjects
{
    public sealed class Finalidade
    {
        private string _value;
        public string Value { get { return _value; } }

        private Finalidade()
        {

        }
        private Finalidade(string descricao)
        {

            if (descricao == "Despesa" || descricao == "despesa")
            {
                _value = "Despesa";
            }
            else if (descricao == "Receita" || descricao == "receita")
            {
                _value = "Receita";
            }
            else if (descricao == "Receita e Despesa" || descricao == "receita e despesa")
            {
                _value = "Receita e Despesa";
            }
            else
            {
                throw new DomainException("Essa Finalidade não obedece a regra de negócios de nossa aplicação:" + descricao);
            }
        }

        public static Finalidade Create(string descricao)
        {
            return new Finalidade(descricao);
        }
    }
}
