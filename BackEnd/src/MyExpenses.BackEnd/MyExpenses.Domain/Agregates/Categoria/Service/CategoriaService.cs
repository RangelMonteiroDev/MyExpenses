using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyExpenses.Domain.Agregates.Categoria.Entitys;
using MyExpenses.Domain.Agregates.Categoria.Interfaces;
using MyExpenses.Domain.Agregates.Transacao.Entitys;
using MyExpenses.Domain.Agregates.Transacao.Interfaces;

namespace MyExpenses.Domain.Agregates.Categoria.Service
{   
    //Camada de Serviço da Camada de Regra de Negócios,
    //Essa camada se comunica com os Repositórios da camada de Infraestrutura
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _categoriaRepository;
        private readonly ITransactionsService _transactionsService;

        public CategoriaService(ICategoriaRepository categoriaRepository, ITransactionsService transactionsService)
        {
            _categoriaRepository = categoriaRepository;
            _transactionsService = transactionsService;
        }
        public async Task<Categorias?> ServiceCreateCategoriaAsync(string descricao, string finalidade)
        {
            return await _categoriaRepository.CreateCategoriaAsync(descricao, finalidade);
        }
        public async Task<List<Categorias>?> ServiceGetAllCategoriasAsync()
        {
            return await _categoriaRepository.GetAllCategoriasAsync();
        }
         public async Task<CategoriaReceitaDespesa> ServiceRelatorioReceitaDespesaPorCategoria()
        {
            var categoriasList = await ServiceGetAllCategoriasAsync();
            var transacoesCategoriasList = new List<List<Transacoes?>>();

            decimal receitaTotal = 0;
            decimal despesaTotal = 0;
            decimal saldo = 0;

            List<Guid> categoriasIDs = new List<Guid>();
            List<string> descrcaoList = new List<string>();
            List<string> finalidadeList = new List<string>();
            List<decimal> receitaTotalList = new List<decimal>();
            List<decimal> despesaTotalList = new List<decimal>();
            List<decimal> saldoList = new List<decimal>();
 
            foreach (var categoria in categoriasList)
            {
                categoriasIDs.Add(categoria.CategoriaID);
                descrcaoList.Add(categoria.Descricao.Value);
                finalidadeList.Add(categoria.Finalidade.Value);
                transacoesCategoriasList.Add(await _transactionsService.ServiceGetByCategoriaIDAsync(categoria.CategoriaID));
            }

            foreach (var transaction in transacoesCategoriasList)
            {
                foreach (var t in transaction)
                {
                    if (t.Tipo.Value == "receita" || t.Tipo.Value == "Receita")
                    {
                        receitaTotal = receitaTotal + t.Valor.Value;
                    }
                    else if(t.Tipo.Value == "despesa" || t.Tipo.Value == "Despesa")
                    {
                        despesaTotal = despesaTotal + t.Valor.Value;
                    }
                }

                receitaTotalList.Add(receitaTotal);
                despesaTotalList.Add(despesaTotal);
                saldoList.Add(receitaTotal - despesaTotal);

                receitaTotal = 0; despesaTotal = 0;
            }

            return CategoriaReceitaDespesa.Create(categoriasIDs, descrcaoList, finalidadeList, receitaTotalList, despesaTotalList, saldoList);
        }

        public async Task<Categorias?> ServiceGetByIDAsync(Guid ID)
        {
            return await _categoriaRepository.GetByIDAsync(ID);
        }

        public async Task<bool> ServiceUpdateCategoriaAsync(Guid ID, string descricao, string finalidade)
        {
            return await _categoriaRepository.UpdateCategoriaAsync(ID, descricao, finalidade);
        }
    }
}
