using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MyExpenses.Domain.Comon;

namespace MyExpenses.Domain.Agregates.Categoria.Entitys
{
    public class CategoriaReceitaDespesa
    {
        private List<Guid> _categoriaID;
        private List<string> _descricao;
        private List<string> _finalidade;
        private List<decimal> _receitaTotal;
        private List<decimal> _despesaTotal;
        private List<decimal> _saldo;

        public List<Guid> CategoriaID { get { return _categoriaID; } set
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
                        _categoriaID = value;
                    }
                }

            } }

        public List<string> Descricao { get { return _descricao; } set
            {
                foreach (var item in value)
                {
                    if (Validations.CheckContainsNumeros(item) || Validations.CheckContainsCarcteresEspeciais(item) || (Validations.CheckContainsNumeros(item) && Validations.CheckContainsCarcteresEspeciais(item)))
                    {
                        throw new DomainException("Esse Descricao não está de acordo com as regras da aplicação");
                    }
                    else
                    {
                        _descricao = value;
                   
                    }
                }
            } }

        public List<string> Finalidade { get { return _finalidade; } set
            {
                foreach (var item in value)
                {
                   
                    if (Validations.CheckContainsNumeros(item) || Validations.CheckContainsCarcteresEspeciais(item) || (Validations.CheckContainsNumeros(item) && Validations.CheckContainsCarcteresEspeciais(item)))
                    {
                        throw new DomainException("Esse Descricao não está de acordo com as regras da aplicação");
                    }
                    else
                    {
                        _finalidade = value;
                    }
                }
            } }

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

        public List<decimal> Saldo { get { return _saldo; } set { _saldo = value; } }

        private CategoriaReceitaDespesa(List<Guid> id, List<string> descricao, List<string> idade,
            List<decimal> receitaTotal, List<decimal> despesaTotal, List<decimal> saldo)
        {
            CategoriaID = id;
            Descricao = descricao;
            Finalidade = idade;
            ReceitaTotal = receitaTotal;
            DespesaTotal = despesaTotal;
            Saldo = saldo;
        }

        public static CategoriaReceitaDespesa Create(List<Guid> id, List<string> Descricao, List<string> idade,
            List<decimal> receitaTotal, List<decimal> despesaTotal, List<decimal> saldo)
        {           
            return new CategoriaReceitaDespesa( id, Descricao, idade, receitaTotal, despesaTotal, saldo);
        }
    }
}