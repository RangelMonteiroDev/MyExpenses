using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyExpenses.Application.DTOs.ValueObjects.Categoria
{
    public class FinalidadeDto
    {
        public string Value { get; set; }

        public FinalidadeDto(string descricao)
        {
            Value = descricao;

        }
    }
}
