using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using MyExpenses.Domain.Comon;

namespace MyExpenses.Domain.Agregates.Pessoa.Entitys
{
    public class PessoaReceitaDespesa
    {   
        //Encapsulamento
        private List<Guid> _pessoaID;
        private List<string> _nome;
        private List<int> _idade;
        private List<decimal> _receitaTotal;
        private List<decimal> _despesaTotal;
        private List<decimal> _saldo;

        //Atributo público que valida a entrada de dados com base da Regra de Negócios
        public List<Guid> PessoaID { get { return _pessoaID; } set
            {
                foreach (var item in value)
                {
                    var novoGuid = new Guid();

                    if (!Guid.TryParse(item.ToString(), out novoGuid))
                    {
                        throw new DomainException($"O Guid fornecido: {novoGuid} não segue as regras de negócio da aplicação.");
                    }
                    else
                    {
                        _pessoaID = value;
                    }
                }

            } }
        //Atributo público que valida a entrada de dados com base da Regra de Negócios
        public List<string> Nome { get { return _nome; } set
            {
                foreach (var item in value)
                {
                    if (Validations.CheckContainsNumeros(item) || Validations.CheckContainsCarcteresEspeciais(item) || (Validations.CheckContainsNumeros(item) && Validations.CheckContainsCarcteresEspeciais(item)))
                    {
                        throw new DomainException("Esse nome não está de acordo com as regras da aplicação");
                    }
                    else
                    {
                        _nome = value;
                   
                    }
                }
            } }
        //Atributo público que valida a entrada de dados com base da Regra de Negócios
        public List<int> Idade { get { return _idade; } set
            {
                foreach (var item in value)
                {
                    if (item < 14)
                    {
                        throw new DomainException("Erro, crianças não podem usar a aplicação");
                     
                    }
                    else
                    {
                        _idade = value;
                    }
                }
            } }
        //Atributo público que valida a entrada de dados com base da Regra de Negócios
        public List<decimal> ReceitaTotal 
        { 
            get { return _receitaTotal; } set 
            {
                foreach (var item in value)
                {
                    if (item < 0)
                    {
                        throw new DomainException("Valores Negativos não são aceitos!");
                    }
                    _receitaTotal = value;
                }
            } 
        }
        //Atributo público que valida a entrada de dados com base da Regra de Negócios
        public List<decimal> DespesaTotal
        {
            get { return _despesaTotal; }
            set
            {
                foreach (var item in value)
                {
                    if (item < 0)
                    {
                        throw new DomainException("Valores Negativos não são aceitos!");
                    }
                    _despesaTotal = value;
                }
            }
        }
        //Atributo público que valida a entrada de dados com base da Regra de Negócios
        public List<decimal> Saldo { get { return _saldo; } set { _saldo = value; } }

        //Construtor encapsulado
        private PessoaReceitaDespesa(List<Guid> id, List<string> nome, List<int> idade,
            List<decimal> receitaTotal, List<decimal> despesaTotal, List<decimal> saldo)
        {
            PessoaID = id;
            Nome = nome;
            Idade = idade;
            ReceitaTotal = receitaTotal;
            DespesaTotal = despesaTotal;
            Saldo = saldo;
        }

        //Método estático para validação de herança
        public static PessoaReceitaDespesa Create(List<Guid> id, List<string> nome, List<int> idade,
            List<decimal> receitaTotal, List<decimal> despesaTotal, List<decimal> saldo)
        {           
            return new PessoaReceitaDespesa( id, nome, idade, receitaTotal, despesaTotal, saldo);
        }
    }
}
//Seria melhor uma Lista de Relatórios ao invés desse Formato? Talvez, mas desse jeito com um único loop
//eu consigo percorrer todas as listas, pode ser menos técnico, mas é mais prático
//Eu precisava de tempo