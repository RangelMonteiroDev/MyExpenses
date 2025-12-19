import { useEffect, useState } from "react";
import { RelatoriosService } from "../../api/relatorios.service";
import { type CategoriaReceitaDespesaDto } from "../../dtos/relatorio.categoria.receita.dto"

export function RelatorioCategoriaDespesa() {

  const [relatorio, setRelatorio] = useState<CategoriaReceitaDespesaDto | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    async function carregarRelatorio() {
      try {
        const data = await RelatoriosService.getReceitaDespesaPorCategoria();
        setRelatorio(data);
      } finally {
        setLoading(false);
      }
    }

    carregarRelatorio();
  }, []); 

  if (loading) {
    return <p>Carregando relatório...</p>;
  }

  if (!relatorio) {
    return <p>Nenhum dado encontrado.</p>;
  }

  const receitaTotalGeral = relatorio.receitaTotal
    .reduce((acc, valor) => acc + valor, 0);

  const despesaTotalGeral = relatorio.despesaTotal
    .reduce((acc, valor) => acc + valor, 0);

  const saldoTotalGeral = receitaTotalGeral - despesaTotalGeral;

  return (
    <div>
      <h1>Relatório Categoria </h1>
      <br />

      <table
        border={1}
        cellPadding={8}
        style={{ borderCollapse: "collapse", width: "100%" }}
      >
        <thead>
          <tr>
            <th>Descricao</th>
            <th>Finalidade</th>
            <th>Receita</th>
            <th>Despesa</th>
            <th>Saldo</th>
          </tr>
        </thead>

        <tbody>
          {relatorio.categoriaID.map((_, index) => (
            <tr key={relatorio.categoriaID[index]}>
              <td>{relatorio.descricao[index]}</td>
              <td>{relatorio.finalidade[index]}</td>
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