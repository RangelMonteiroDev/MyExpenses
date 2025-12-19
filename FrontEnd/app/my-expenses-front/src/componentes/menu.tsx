import { Link } from "react-router-dom";

export function Menu() {
  return (//NavBar linkada com as rotas das lists e forms
    <nav style={{ padding: "10px", borderBottom: "1px solid #ccc" }}>
      <Link to="/" style={{ marginRight: 10 }}>Home</Link>
      <Link to="/pessoas" style={{ marginRight: 10 }}>Pessoas</Link>
      <Link to="/categorias" style={{ marginRight: 10 }}>Categorias</Link>
      <Link to="/transactions" style={{ marginRight: 10 }}>Transações</Link>
      <Link to="/relatorio-pessoa"style={{ marginRight: 10 }}>TotalPessoa</Link>
      <Link to="/relatorio-categoria"style={{ marginRight: 10 }}>TotalCategoria</Link>
    </nav>
  );
}
