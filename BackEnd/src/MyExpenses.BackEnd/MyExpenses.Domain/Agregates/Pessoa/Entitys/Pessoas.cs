using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;
using MyExpenses.Domain.Agregates.Pessoa.Events;
using MyExpenses.Domain.Agregates.Pessoa.ValueObjects;
using MyExpenses.Domain.Comon;

namespace MyExpenses.Domain.Agregates.Pessoa.Entitys
{
    public class Pessoas : EntityBase
    {   
        //uso de encapsulamento para proteger as propriedades
        //gosto de usar filds, minha camada de dominio tentou usar ao máximo DDD
        private Guid _pessoaID;//<= uso de Guid e não int, para não depender de Id do Banco de dados
        //Não queria depender de ID auto incremental, foco em DDD, Dominio forte, rico e independente
        private Nome _nome;//<=Uso de ValueObjects que só aceitam dados baseados em regra de negócios
        private Idade _idade;
        private bool _ativo;

        protected Pessoas()
        {
           //construtor vazio pedido por EfCore9 para poder criar a Tabela     
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]//Chave primaria não auto incremental, mas UUID
        public Guid PessoaID { get { return _pessoaID; }}
        public Nome Nome { get { return _nome; } set { _nome = value; } }
        public Idade Idade { get { return _idade; } set { _idade = value; } }
        public bool Ativo { get { return _ativo; } }
        //existem atributos públicos que retornam os dados
        private Pessoas(string nome, int idade)
        {
            try
            {   //ValueObjects tem métodos próprios que validam os dados
                _pessoaID = Guid.NewGuid();
                Nome = Nome.Create(nome);
                Idade = Idade.Create(idade);
                _ativo = true;

                //Eu crio uma entity como cópia da entity original e envio para os Eventos de Dominio
                var pessoa = new Pessoas(PessoaID, nome, idade, Ativo);

                var evento = new PessoaCadastradaEvent(pessoa, "Novo usuário criado com sucesso no Sistema!");

                AdicionarEventosNaFila(evento);//<=Inserindo evento na fila de eventos
            }
            catch (Exception ex)
            {

                throw new DomainException(ex.Message);//Se ocorrer falha, lança exeção
            }
        }

        public Pessoas(Guid pessoaID, string nome, int idade, bool ativo)
        {
            _pessoaID = pessoaID;
            _nome = Nome.Create(nome);
            _idade = Idade.Create(idade);
            _ativo = ativo;
        }

        //Métodos para gerenciar fila de Eventos
        private void AdicionarEventosNaFila(IDomainEvent request) => AddDomainEvent(request);
        private void LimparListaDeEventos() => ClearDomainEvents();

        public static Pessoas Create (string nome, int idade)
        {//Método estático para criar instância, a ideia original era encapsular todos os construtores
            return new Pessoas(nome, idade);
        }

        //Método para atualizar Entity
        public bool UpdatePessoa(string nome, int idade)
        {
            try
            {
                Nome = Nome.Create(nome);
                Idade = Idade.Create(idade);

                var pessoa = new Pessoas(PessoaID, nome, idade, Ativo);

                var evento = new PessoaAtualizadaEvent(pessoa, "Usuário teve dados alterados!");

                AdicionarEventosNaFila(evento);//<= Adicionando Evento na Fila

                return true;//<= Confirmando aleração
            }
            catch (Exception ex)
            {

                throw new DomainException(ex.Message);
            }
        }

        public bool DeletePessoa()
        {
            try
            {
                _ativo = false;//<= soft-delete, mais prático

                var pessoa = new Pessoas(this.PessoaID, this.Nome.Value, this.Idade.Value, this.Ativo);

                var evento = new PessoaDeletadaEvent(pessoa, "Esse Usuário foi deletado de nossa base de dados!");

                AdicionarEventosNaFila(evento);

                return true;
            }
            catch (Exception ex)
            {

                throw new DomainException(ex.Message);

                throw;
            }
        }

    }
}
