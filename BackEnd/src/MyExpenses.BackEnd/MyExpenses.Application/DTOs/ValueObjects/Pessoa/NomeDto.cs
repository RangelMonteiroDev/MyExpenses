using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyExpenses.Application.DTOs.ValueObjects.Pessoa
{
    public class NomeDto
    {
        public string Value { get; set; }

        public NomeDto(string nome)
        {
            Value = nome;
        }
    }
}
