using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyExpenses.Application.Comon;
using MyExpenses.Application.DTOs.ValueObjects.Categoria;
using MyExpenses.Domain.Agregates.Categoria.ValueObjects;

namespace MyExpenses.Application.DTOs.Entitys
{
    public class CategoriaDto : DtoBase
    {
    public Guid CategoriaID { get; set; }
    public string Descricao { get; set; }
    public string Finalidade { get; set; }

    public CategoriaDto(Guid categoriaID, string descricao, string finalidade)
    {
        CategoriaID = categoriaID;
        Descricao = descricao;
        Finalidade = finalidade;
    }

    }
}
