import { PessoasService } from "../../api/pessoa.service";
import { type PessoaDto } from "../../dtos/pessoa.dto";
import { useEffect, useState } from "react";
import type { pessoaUpdate } from "../../dtos/pessoaUpdate.dto";
import type { pessoaCreate } from "../../dtos/pessoaCreate.dto";
import { useParams } from "react-router-dom";
import type { PessoaDtoID } from "../../dtos/pessoa.id.dto";

export function PessoaForm() {
  const {id} = useParams<{id:string}>();//Recebendo o id do usuário via parametro da query

  const [pessoa,setPessoa]=useState<PessoaDto|null>(null);//Criando constante para receber os dados da API
  const [nome,setNome]=useState("");
  const [idade,setIdade]=useState(0);

  //Fazendo requisição para API para buscar dados via ID
  useEffect(()=>{
    async function fetchPessoa(){
        if(id){
            const pessoaID : PessoaDtoID = {PessoaDtoID : id as string}
            console.log(pessoaID);
            const response = await PessoasService.getById(pessoaID);
        setPessoa(response);//armazenando dados da API

      // popular campos
        setNome(response.nome);//preenchendo campos com dados a API
        setIdade(response.idade);
        }
    }

    fetchPessoa();//Atenção: os campos só serão populados com dados da API na operação de Update
  },[]);

    return (
    <div>
      <h1>Pessoa Form</h1>
      <div>
        <div>
          <label>Nome:</label>
          <input type="text" value={nome} onChange={(e)=>setNome(e.target.value)} />
        </div>
        <div>
          <label>Idade:</label>
          <input type="number" value={idade} onChange={(e)=>setIdade(Number(e.target.value))} />
        </div>
      </div>
      <button onClick={async()=>{

              if(pessoa){
                // Atualizar pessoa existente
                const newPesssoaUpdate: pessoaUpdate={PessoaDtoID: pessoa.pessoaDtoID,
                  nome:nome,
                  idade: idade,
                };
                await PessoasService.update(newPesssoaUpdate);
                alert("Pessoa atualizada com sucesso")
              }else{
                // Criar nova pessoa
                const newPessoaCreate : pessoaCreate={
                  nome: nome,
                  idade: idade,
                };
               if (newPessoaCreate.idade < 15) {
                  alert("A idade mínima para cadastro é 15 anos.");
               }
               else{
                 await PessoasService.create(newPessoaCreate);
                 alert("Pessoa cadastrada com sucesso!");
               }
              }
            }}>
              Salvar
            </button>
    </div>
     );
}