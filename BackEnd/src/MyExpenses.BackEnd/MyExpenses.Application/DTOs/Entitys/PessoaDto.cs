using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyExpenses.Application.Comon;
using MyExpenses.Application.DTOs.ValueObjects.Pessoa;

namespace MyExpenses.Application.DTOs.Entitys
{
    public class PessoaDto : DtoBase
    {
        public Guid PessoaDtoID { get; set; }
        public string Nome { get; set; }
        public int Idade { get; set; }
        public bool Ativo { get; set; }

        public PessoaDto(Guid pessoaDtoID, string nome, int idade, bool ativo)
        {
            PessoaDtoID = pessoaDtoID;
            Nome = nome;
            Idade = idade;
            Ativo = ativo;
        }
    }
}
