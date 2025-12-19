using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyExpenses.Domain.Comon;

namespace MyExpenses.Domain.Agregates.Pessoa.ValueObjects
{   
    //Value objects: Classes que são usadas como propriedades
    public sealed class Idade
    {   
        //Elas possuem seus proprios atributos e encapsulamento
        private int _value;
        private string _classe;
        private bool _adulto;

        public int Value { get { return _value; } }
        public string Classe { get { return _classe; } }
        public bool Adulto { get { return _adulto; } }

        private Idade()
        {

        }
        private Idade(int idade)
        {   
            //Dados devem ser validados com base em regra de negócios
            if (idade >= 18)
            {
                _adulto = true;

                if (idade >= 18 && idade <= 30 )
                {
                    _value = idade;
                    _classe = "Jovem Adulto";
                }
                else if (idade >= 31 && idade <= 50)
                {
                    _value = idade;
                    _classe = "Meia Idade";
                }
                else
                {
                    _value = idade;
                    _classe = "Idoso";
                }
            }
            else
            {
                if (idade >= 14 && idade <= 17)
                {
                    _value = idade;
                    _adulto = false;
                    _classe = "Adolescente";
                }
                else
                {   //Lançamento de exessão caso acontessa violação da regra de negócios
                    throw new DomainException("Error: crianças não podem usar esse aplicativo!");
                }
            }
        }

        public static Idade Create(int idade)
        {
            return new Idade(idade);
        }

    }
}
