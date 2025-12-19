using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyExpenses.Domain.Comon;

namespace MyExpenses.Application.DTOs.ValueObjects.Categoria
{
    public class DescricaoDto
    {
        public string Value { get; set; }

        public DescricaoDto(string descricao)
        {
            Value = descricao;

        }
    }
}
