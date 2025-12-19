using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyExpenses.Application.DTOs.ValueObjects.Transaction
{
    public class ValorDto
    {
        public decimal Value { get; set; }

        public ValorDto(decimal valor)
        {
            Value = valor;
        }
    }
}
