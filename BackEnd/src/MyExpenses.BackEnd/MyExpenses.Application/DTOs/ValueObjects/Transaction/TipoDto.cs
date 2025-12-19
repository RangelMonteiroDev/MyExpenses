using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyExpenses.Application.DTOs.ValueObjects.Transaction
{
    public class TipoDto
    {
        public string Value { get; set; }

        public TipoDto(string tipo)
        {
            Value = tipo;
        }
    }
}
