using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyExpenses.Domain.Agregates.Pessoa.Entitys;
using MyExpenses.Domain.Agregates.Pessoa.Interfaces;
using MyExpenses.Domain.Agregates.Transacao.Entitys;
using MyExpenses.Domain.Agregates.Transacao.Interfaces;

namespace MyExpenses.Domain.Agregates.Pessoa.Service
{   
    //Essa camada se comunica com a camada de Infraestrutura através desses services
    //os services se comunicam com os repositorios da camada de infrastrutura
    public class PessoaService : IPessoaService
    {
        private readonly IPessoaRepository _pessoaRepository;
        private readonly ITransactionsService _transactionsService;
        public PessoaService(IPessoaRepository pessoaRepository, ITransactionsService transactionsService)
        {
            _pessoaRepository = pessoaRepository;
            _transactionsService = transactionsService;
        }
        public async Task<Pessoas?> ServiceCreatePessoaAsync(string nome, int idade)
        {
            return await _pessoaRepository.CreatePessoaAsync(nome, idade);
        }

        public async Task<bool> ServiceDeletePessoaAsync(Guid ID)
        {
            return await _pessoaRepository.DeletePessoaAsync(ID);
        }

        public async Task<List<Pessoas>?> ServiceGetAllPessoasAsync(bool ativo)
        {
            return await _pessoaRepository.GetAllPessoasAsync(ativo);
        }

        public async Task<Pessoas?> ServiceGetByIDAsync(Guid ID)
        {
            return await _pessoaRepository.GetByIDAsync(ID);
        }

        //Consulta do relatório    
        public async Task<PessoaReceitaDespesa> ServiceRelatorioReceitaDespesaPorPessoa(bool ativos)
        {
            var pessoasAtivasList = await ServiceGetAllPessoasAsync(ativos);//primeiro buscar todas as pessoas
            var transacoesPessoasList = new List<List<Transacoes?>>();//segundo criar uma lista de transações

            //interadores
            decimal receitaTotal = 0;
            decimal despesaTotal = 0;
            decimal saldo = 0;

            //listas para armazenar os dados
            List<Guid> pessoaIDs = new List<Guid>();
            List<string> nomeList = new List<string>();
            List<int> idadeList = new List<int>();
            List<decimal> receitaTotalList = new List<decimal>();
            List<decimal> despesaTotalList = new List<decimal>();
            List<decimal> saldoList = new List<decimal>();

            //Percorrer a lisat de pessoas ativas
            foreach (var pessoa in pessoasAtivasList)
            {
                pessoaIDs.Add(pessoa.PessoaID);
                nomeList.Add(pessoa.Nome.Value);
                idadeList.Add(pessoa.Idade.Value);
                transacoesPessoasList.Add(await _transactionsService.ServiceGetByIDAsync(pessoa.PessoaID));
                //buscar transações com base do ID e adiconar na lista de transações
            }

            //Percorrer a lista de transações    
            foreach (var transaction in transacoesPessoasList)
            {   
                //Percorrer dados de cada transação relacionada a cada Pessoa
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

                //Adicionar valores e calcular saldo
            }

            //Criando relatório com base nos dados
            return PessoaReceitaDespesa.Create(pessoaIDs, nomeList, idadeList, receitaTotalList, despesaTotalList, saldoList);
        }
        
        public async Task<bool> ServiceUpdatePessoaAsync(Guid ID, string nome, int idade)
        {
            return await _pessoaRepository.UpdatePessoaAsync(ID, nome, idade);
        }
    }
}
