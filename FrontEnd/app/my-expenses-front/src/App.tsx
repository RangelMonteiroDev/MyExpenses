import { BrowserRouter, Routes, Route } from "react-router-dom";
import { Layout } from "./componentes/layout";

import { Home } from "./pages/home";
import { Pessoas } from "./pages/lists/pessoas";
import { Categorias } from "./pages/lists/categorias";
import { Transactions } from "./pages/lists/transactions";
import { RelatorioPessoaDespesa } from "./pages/lists/relatorio.pessoa.despesa";
import { RelatorioCategoriaDespesa } from "./pages/lists/relatorio.categoria.despesa";
import { PessoaForm } from "./pages/forms/pessoa.form";
import TransactionsForm from "./pages/forms/transactions.form";
import CategoriaForm from "./pages/forms/categoria.form";

function App() {
  return (//Rotas da Front, algumas são visiveis apenas na listagem
    <BrowserRouter>
      <Layout>
        <Routes>
          <Route path="/" element={<Home />} />
          <Route path="/pessoas" element={<Pessoas />} />
          <Route path="/categorias" element={<Categorias/>} />
          <Route path="/transactions" element={<Transactions />} />
          <Route path="/relatorio-pessoa" element={<RelatorioPessoaDespesa />} />
          <Route path="/relatorio-categoria" element={<RelatorioCategoriaDespesa />} />
          <Route path="/pessoas/form/:id" element={<PessoaForm/>} />
          <Route path="/transactions/form" element={<TransactionsForm/>} />
          <Route path="/categorias/form/:id" element={<CategoriaForm/>} />
        </Routes>
      </Layout>
    </BrowserRouter>
  );
}

export default App;
