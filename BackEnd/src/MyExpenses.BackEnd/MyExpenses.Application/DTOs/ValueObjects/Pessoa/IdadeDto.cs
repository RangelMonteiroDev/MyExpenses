using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyExpenses.Domain.Agregates.Pessoa.ValueObjects;
using MyExpenses.Domain.Comon;

namespace MyExpenses.Application.DTOs.ValueObjects.Pessoa
{
    public class IdadeDto
    {
        public int Value { get; set; }
        public string Classe { get; set; }
        public bool Adulto { get; set; }

        public IdadeDto(int idade)
        {
            if (idade >= 18)
            {
                Adulto = true;

                if (idade >= 18 && idade <= 30)
                {
                    Value = idade;
                    Classe = "Jovem Adulto";
                }
                else if (idade >= 31 && idade <= 50)
                {
                    Value = idade;
                    Classe = "Meia Idade";
                }
                else
                {
                    Value = idade;
                    Classe = "Idoso";
                }
            }
            else
            {
                if (idade >= 14 && idade <= 17)
                {
                    Value = idade;
                    Adulto = false;
                    Classe = "Adolescente";
                }

            }
        }
    }
}
