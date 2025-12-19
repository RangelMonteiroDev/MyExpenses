using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using MyExpenses.Domain.Agregates.Categoria.Entitys;
using MyExpenses.Domain.Agregates.Categoria.ValueObjects;
using MyExpenses.Domain.Agregates.Pessoa.Entitys;
using MyExpenses.Domain.Agregates.Pessoa.Events;
using MyExpenses.Domain.Agregates.Pessoa.ValueObjects;
using MyExpenses.Domain.Agregates.Transacao.Events;
using MyExpenses.Domain.Agregates.Transacao.ValueObjects;
using MyExpenses.Domain.Comon;

namespace MyExpenses.Domain.Agregates.Transacao.Entitys
{
    public class Transacoes : EntityBase
    {
        private Guid _transactionID;
        private Descricao _descricao;
        private Valor _valor;
        private Tipo _tipo;

        protected Transacoes()
        {

        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public Guid TransactionID { get { return _transactionID; } }
        public Descricao Descricao 
        { 
            get { return _descricao; } set 
            { 
                _descricao = value;
            } }
        public Valor Valor
        {
            get { return _valor; }
            set
            {
                _valor = value;
            }
        }
        public Tipo Tipo
        {
            get { return _tipo; }
            set
            {
                _tipo = value;
            }
        }
        public Guid CategoriaID { get; private set; }
        public Categorias Categoria { get; private set; }
        public Guid PessoaID { get; private set; }
        public Pessoas Pessoa { get; private set; }


        private Transacoes( string descricao, decimal valor, string tipo, 
                Guid categoriaID, Categorias categorias, Guid pessoaID, Pessoas pessoas )
        {
            try
            {
                if (pessoas.Idade.Value < 18 && tipo == "receita")
                {
                    throw new DomainException("Menores de Idade não podem fazer transacoes de receita"); 
                }
                else if (categorias.Finalidade.Value != tipo)
                {
                    throw new DomainException($" finalidade:{categorias.Finalidade.Value}, categoria:{tipo}");
                }

                _transactionID = Guid.NewGuid();
                Descricao = Descricao.Create(descricao);
                Valor = Valor.Create(valor);
                Tipo = Tipo.Create(tipo);
                CategoriaID = categoriaID;
                Categoria = categorias;
                PessoaID = pessoaID;
                Pessoa = pessoas;


                var transaction = new Transacoes(_transactionID, descricao, valor, tipo,
                categoriaID, categorias, pessoaID, pessoas);

                var evento = new TransactionCadastradaEvent(transaction, "Nova transacao cadastrada com sucesso no Sistema!");

                AdicionarEventosNaFila(evento);
            }
            catch (Exception ex)
            {

                throw new DomainException(ex.Message);
            }
        }

        public Transacoes(Guid transactionID, string descricao, decimal valor, string tipo, Guid categoriaID, Categorias categorias, Guid pessoaID, Pessoas pessoas)
        {
            _transactionID = transactionID;
            Descricao = Descricao.Create(descricao);
            Valor = Valor.Create(valor);
            Tipo = Tipo.Create(tipo);
            CategoriaID = categoriaID;
            Categoria = categorias;
            PessoaID = pessoaID;
            Pessoa = pessoas;
        }

        private void AdicionarEventosNaFila(IDomainEvent request) => AddDomainEvent(request);
        private void LimparListaDeEventos() => ClearDomainEvents();

        public static Transacoes Create(string descricao, decimal valor, string tipo, 
            Guid categoriaID, Categorias categorias, Guid pessoaID, Pessoas pessoas)
        {
            return new Transacoes( descricao, valor, tipo,
                categoriaID, categorias, pessoaID, pessoas);
        }

    }
}
