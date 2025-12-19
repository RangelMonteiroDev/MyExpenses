using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using MyExpenses.Domain.Agregates.Categoria.Events;
using MyExpenses.Domain.Agregates.Categoria.ValueObjects;
using MyExpenses.Domain.Agregates.Pessoa.Entitys;
using MyExpenses.Domain.Agregates.Pessoa.Events;
using MyExpenses.Domain.Agregates.Pessoa.ValueObjects;
using MyExpenses.Domain.Comon;

namespace MyExpenses.Domain.Agregates.Categoria.Entitys
{
    public class Categorias : EntityBase
    {
        private Guid _categoriaID;
        private Descricao _descricao;
        private Finalidade _finalidade;

        protected Categorias() { }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid CategoriaID { get { return _categoriaID; } }
        public Descricao Descricao { get { return _descricao; } set { _descricao = value; } }
        public Finalidade Finalidade { get { return _finalidade; } set { _finalidade = value; } }


        private Categorias(string descricao, string finalidade)
        {
            try
            {
                _categoriaID = Guid.NewGuid();
                Descricao = Descricao.Create(descricao);
                Finalidade = Finalidade.Create(finalidade);


                var categoria = new Categorias(_categoriaID, descricao, finalidade);

                var evento = new CategoriaCadastradaEvent(categoria, "Nova Categoria criada com sucesso no Sistema!");

                AdicionarEventosNaFila(evento);
            }
            catch (Exception ex)
            {

                throw new DomainException(ex.Message);
            }
        }

        public Categorias(Guid ID, string descricao, string finalidade)
        {
            _categoriaID = ID;
            Descricao = Descricao.Create(descricao);
            Finalidade = Finalidade.Create(finalidade);
        }

        private void AdicionarEventosNaFila(IDomainEvent request) => AddDomainEvent(request);
        private void LimparListaDeEventos() => ClearDomainEvents();

        public static Categorias Create(string descricao, string finalidade)
        {
            return new Categorias(descricao, finalidade);
        }

        public bool UpdateCategorias(string descricao, string finalidade)
        {
            try
            {

                var categoria = new Categorias(descricao, finalidade);

                var evento = new CategoriaAtualizadaEvent(categoria, "Categoria teve dados alterados!");

                AdicionarEventosNaFila(evento);

                return true;
            }
            catch (Exception ex)
            {

                throw new DomainException(ex.Message);
            }
        }
    }
}
