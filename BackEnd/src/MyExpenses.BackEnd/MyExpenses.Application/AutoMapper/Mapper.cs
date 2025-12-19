using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using MyExpenses.Application.Comon;
using MyExpenses.Application.DTOs.Entitys;
using MyExpenses.Application.DTOs.Relatorios;
using MyExpenses.Application.DTOs.ValueObjects.Categoria;
using MyExpenses.Application.DTOs.ValueObjects.Pessoa;
using MyExpenses.Application.DTOs.ValueObjects.Transaction;
using MyExpenses.Domain.Agregates.Categoria.Entitys;
using MyExpenses.Domain.Agregates.Categoria.ValueObjects;
using MyExpenses.Domain.Agregates.Pessoa.Entitys;
using MyExpenses.Domain.Agregates.Pessoa.ValueObjects;
using MyExpenses.Domain.Agregates.Transacao.Entitys;
using MyExpenses.Domain.Agregates.Transacao.ValueObjects;

namespace MyExpenses.Application.AutoMapper
{   
    //Classe para mapeamento automatico de dados
    //Não usei ela para os dados que vc vê na tela
    public class Mapper : Profile
    {   
        public Mapper() {

          CreateMap<Categorias, CategoriaDto>()
    .ForMember(d => d.Descricao,
        o => o.MapFrom(s => s.Descricao.Value))
    .ForMember(d => d.Finalidade,
        o => o.MapFrom(s => s.Finalidade.Value));

        CreateMap<DtoBase,CategoriaDto>().ReverseMap();
      
        CreateMap<PessoaReceitaDespesaDto, PessoaReceitaDespesa>().ReverseMap();
        CreateMap<PessoaDto, Pessoas>().ReverseMap();
        CreateMap<TransactionsDto, Transacoes>().ReverseMap();
      //Automapper tem dificuldades com ValueObjects
            
        }
    }
}
