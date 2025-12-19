import { TransactionsService } from "../../api/transactions.service";
import { useEffect, useState} from "react";
import type { CategoriaDto } from "../../dtos/categorias.dto";
import type { PessoaDto } from "../../dtos/pessoa.dto";
import type { transactionsCreate } from "../../dtos/transactionsCreate.dto";
import { CategoriasService } from "../../api/categorias.service";
import { PessoasService } from "../../api/pessoa.service";
import type { CategoriaDtoID } from "../../dtos/categoria.id.dto";
import type { PessoaDtoID } from "../../dtos/pessoa.id.dto";

export default function TransactionsForm() {

  const [categorias,setCategorias]=useState<CategoriaDto[]>([]);
  const [pessoas,setPessoas]=useState<PessoaDto[]>([]);
  const [descricao,setDescricao]=useState("");
  const [tipo,setTipo]=
  useState<"Despesa" | "Receita" | "Despesa e Receita">("Despesa");
  const [valor,setValor]=useState(0);
  const [categoriaID,setCategoriaID]=useState<string | null>(null);
  const [pessoaID,setPessoaID]=useState<string | null>(null);
  //const [pessoaName,setPessoaName]=useState<string>("");
  //const [categoriaDesc,setCategoriaDesc]=useState<string>("");

  useEffect(()=>{
    async function fetchCategoria(){

        const pessoasData = await PessoasService.getAll(true);
        setPessoas(pessoasData);
        const categoriasData = await CategoriasService.getAll(true);
        setCategorias(categoriasData);
    }

    fetchCategoria();
  },[]);

    return (
        <div>
            <h1>Transactions Form</h1>
            <div>
                <div>
                    <label>Descrição:</label>
                    <input type="text" value={descricao} onChange={(e)=>setDescricao(e.target.value)} />
                </div>
                <div>
                    <label>Tipo:</label>
                    <select value={tipo}  onChange={(e) =>
                    setTipo(e.target.value as "Despesa" | "Receita" | "Despesa e Receita")}>
                        <option value="Receita">Receita</option>
                        <option value="Despesa">Despesa</option>
                    </select>
                </div>
                <div>
                    <label>Valor:</label>
                    <input type="number" value={valor} onChange={(e)=>setValor(Number(e.target.value))} />
                </div>
                <div>
                    <select
                    value={categoriaID ?? ""}
                    onChange={(e) => setCategoriaID(e.target.value)}
                    >
                    <option value="">Selecione uma categoria</option>
                    {categorias.map((categoria) => (
                        <option
                        key={categoria.categoriaID}
                        value={categoria.categoriaID}
                        >
                        {categoria.descricao}
                        </option>
                    ))}
                    </select>

                </div>
                <div>
                    <select
                    value={pessoaID ?? ""}
                    onChange={(e) => setPessoaID(e.target.value)}
                    >
                    <option value="">Selecione uma pessoa</option>
                    {pessoas.map((pessoa) => (
                        <option
                        key={pessoa.pessoaDtoID}
                        value={pessoa.pessoaDtoID}
                        >
                        {pessoa.nome}
                        </option>
                    ))}
                    </select>
                </div>
            </div>

            <button onClick={async()=>{
                const categID : CategoriaDtoID = { CategoriaDtoID:categoriaID as string};
                const pessID : PessoaDtoID = {PessoaDtoID : pessoaID as string}
                const categoriaDTO = await CategoriasService.getById(categID);
                const pessoaDTO = await PessoasService.getById(pessID);
                const newTransaction:transactionsCreate={
                    descricao:descricao,
                    tipo: categoriaDTO.finalidade as "Receita" | "Despesa",
                    valor: valor,
                    categoriaDtoID:categoriaDTO.categoriaID,
                    categoriaDto: categoriaDTO,
                    pessoaDtoID:pessoaDTO.pessoaDtoID,
                    pessoas:pessoaDTO,
                };
                if (tipo as "Receita" | "Despesa" != categoriaDTO.finalidade) {
                    
                    alert("Necessário abrir a lista e clicar em um item");
                }
                else if(pessoaDTO.idade < 18 && tipo as "Receita" | "Despesa" == "Receita"){
                    alert("Menores não podem cadastrar Receitas")
                }
                else{
                    await TransactionsService.create(newTransaction);
                    alert("Transação realizada com sucesso!");
                }    
            }}> Salvar</button>
        </div>
        );
}