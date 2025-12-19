import { useEffect, useState } from "react";
import { CategoriasService } from "../../api/categorias.service";
import { type CategoriaDto } from "../../dtos/categorias.dto";
import { Link } from "react-router-dom";

export function Categorias() {
  const [categorias, setCategorias] = useState<CategoriaDto[]>([]);

  useEffect(() => {
    CategoriasService.getAll(true).then(setCategorias);
  }, []);

  return (
    <div>
      <h1>Categorias</h1>
      <ul>
        {categorias.map((c) => (

          <li key={c.categoriaID}>
            {c.descricao} - {c.finalidade}

          </li>
        ))}
      </ul>
      <Link to="/categorias/form/''">
        <button>
          Adicionar Categoria
        </button>
      </Link>
    </div>
  );
}

