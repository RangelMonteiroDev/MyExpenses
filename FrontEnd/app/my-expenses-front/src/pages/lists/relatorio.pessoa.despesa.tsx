import { useEffect, useState } from "react";
import { RelatoriosService } from "../../api/relatorios.service";
import { type PessoaReceitaDespesaDto } from "../../dtos/relarios.pessoa.receita.dto";

export function RelatorioPessoaDespesa() {

  const [relatorio, setRelatorio] = useState<PessoaReceitaDespesaDto | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    async function carregarRelatorio() {
      try {
        const data = await RelatoriosService.getReceitaDespesaPorPessoa();//Busacndo dados pela API
        //e setando na constante de relatorios
        setRelatorio(data);
      } finally {
        setLoading(false);
      }
    }

    carregarRelatorio();
  }, []); 
  //Lógica de Carregamento de dados
  if (loading) {
    return <p>Carregando relatório...</p>;
  }

  if (!relatorio) {
    return <p>Nenhum dado encontrado.</p>;
  }

  const receitaTotalGeral = relatorio.receitaTotal
    .reduce((acc, valor) => acc + valor, 0);//usando reduce para soma de valores em looping

  const despesaTotalGeral = relatorio.despesaTotal
    .reduce((acc, valor) => acc + valor, 0);//usando reduce para soma de valores em looping

  const saldoTotalGeral = receitaTotalGeral - despesaTotalGeral;

  return (
    <div>
      <h1>Relatório Pessoa </h1>
      <br />

      <table
        border={1}
        cellPadding={8}
        style={{ borderCollapse: "collapse", width: "100%" }}
      >
        <thead>
          <tr>
            <th>Nome</th>
            <th>Idade</th>
            <th>Receita</th>
            <th>Despesa</th>
            <th>Saldo</th>
          </tr>
        </thead>

        <tbody>
          {//Looping sobre dados da API para inserir dados na tabela html.
          relatorio.nome.map((_, index) => (
            <tr key={relatorio.pessoaID[index]}>
              <td>{relatorio.nome[index]}</td>
              <td>{relatorio.idade[index]}</td>
              <td>{relatorio.receitaTotal[index].toFixed(2)}</td>
              <td>{relatorio.despesaTotal[index].toFixed(2)}</td>
              <td>{relatorio.saldo[index].toFixed(2)}</td>
            </tr>
          ))}
        </tbody>

        <tfoot>
          <tr>
            <th>Total Geral</th>
            <th>-</th>
            <th>{receitaTotalGeral.toFixed(2)}</th>
            <th>{despesaTotalGeral.toFixed(2)}</th>
            <th>{saldoTotalGeral.toFixed(2)}</th>
          </tr>
        </tfoot>
      </table>
    </div>
  );
}