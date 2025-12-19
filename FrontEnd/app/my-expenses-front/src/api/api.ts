import axios from "axios";

export const api = axios.create({
  baseURL: "http://localhost:5237/api",
  headers: {
    "Content-Type": "application/json",
  },
});//Aqui a aplicação React estabelece a conexão com a API .NET(C#), via axios