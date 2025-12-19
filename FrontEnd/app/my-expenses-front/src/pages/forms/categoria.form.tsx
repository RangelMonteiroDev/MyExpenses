import { CategoriasService } from "../../api/categorias.service";
import { useEffect,useState } from "react";
import { type CategoriaDto } from "../../dtos/categorias.dto";
import type { categoriaCreate } from "../../dtos/categoriaCreate.dto";
import { useParams } from "react-router-dom";
import type { CategoriaDtoID } from "../../dtos/categoria.id.dto";

export default function CategoriaForm() {
  
  const {id} = useParams<{id:string}>();

  const [categoria,setCategoria]=useState<CategoriaDto|null>(null);
  const [descricao,setDescricao]=useState("");
  const [finalidade, setFinalidade] =
  useState<"Despesa" | "Receita" | "Despesa e Receita">("Despesa");


  useEffect(()=>{
    async function fetchCategoria(){
       if(id){
        const categID : CategoriaDtoID={CategoriaDtoID : id as string}
        const response = await CategoriasService.getById(categID);
        setCategoria(response);

      // popular campos
        setDescricao(response.descricao);
        setFinalidade(response.finalidade as "Despesa" | "Receita" | "Despesa e Receita" );
       }
    }

    fetchCategoria();
  },[id]);


  return(
    <div>
      <h1>Categoria Form</h1>
      <div>
        <div>
          <label>Descrição:</label>
          <input type="text" value={descricao} onChange={(e)=>setDescricao(e.target.value)} />
        </div>
        <div>
          <label>Finalidade:</label>
          <select
            value={finalidade}
            onChange={(e) =>
              setFinalidade(e.target.value as "Despesa" | "Receita" | "Despesa e Receita")
            }
          >
            <option value="Despesa">Despesa</option>
            <option value="Receita">Receita</option>
            <option value="Despesa e Receita">Despesa e Receita</option>
          </select>
        </div>
      </div>
      <button  
      type="button"
      onClick={()=>{
        //alert(finalidade);
        const newCategoria:categoriaCreate={
          descricao:descricao,
          finalidade: finalidade as "Despesa" | "Receita" | "Despesa e Receita"
        };
        if(categoria){
          // Atualizar categoria existente
           CategoriasService.update(categoria.categoriaID ,newCategoria);
        }else{
          // Criar nova categoria
          CategoriasService.create(newCategoria);
           alert("Categoria cadastrada com sucesso!");
        }
      }}>
        Salvar
      </button>
    </div>
  );
}