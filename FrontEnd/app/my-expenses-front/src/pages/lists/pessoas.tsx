
import { useEffect, useState } from "react";
import { PessoasService } from "../../api/pessoa.service";
import { type PessoaDto } from "../../dtos/pessoa.dto";
import { Link } from "react-router-dom";
import type { PessoaDtoID } from "../../dtos/pessoa.id.dto";

export function Pessoas() {
  const [pessoas, setPessoas] = useState<PessoaDto[]>([]);//Criando constante para receber os dados da API

  useEffect(() => {
    PessoasService.getAll(true).then(setPessoas);//Fazendo requisição para API para buscar dados
  }, []);

  return (
    <div>
      <h1>Pessoas</h1>
      <ul>
        {//Fazendo looping sobre os dados que vieram da API
        pessoas.map((p) => (

          <li key={p.pessoaDtoID}> 
            {p.nome} - {p.idade} anos
            <button onClick={async () => {
              const pessoaDtoID : PessoaDtoID = {PessoaDtoID : p.pessoaDtoID}
              await PessoasService.delete(pessoaDtoID);
              setPessoas((prev) =>
                prev.filter((pessoa) => pessoa.pessoaDtoID !== p.pessoaDtoID)
              );
            }}>Delete</button>
            <Link to={`/pessoas/form/${p.pessoaDtoID}`}>
              <button>Edit</button>
            </Link>
          </li>
        ))}
      </ul>
      <Link to="/pessoas/form/''">
        <button>
          Adicionar Pessoa
        </button>
      </Link>
    </div>
  );
}
