# MyExpenses

## 📌 Visão Geral

**MyExpenses** é uma aplicação **cliente-servidor** desenvolvida para controle financeiro pessoal, composta por:

* **Frontend** em **React + TypeScript**
* **Backend** em **.NET 9**, utilizando **DDD (Domain-Driven Design)** e **CQRS**
* **Banco de dados PostgreSQL local**, com persistência via **Entity Framework Core**

O objetivo do projeto é demonstrar organização arquitetural, separação de responsabilidades e boas práticas de desenvolvimento para uma **avaliação técnica**.

---

## 🏗️ Arquitetura Geral

A aplicação segue uma arquitetura em camadas inspirada em **Clean Architecture**:

```text
Frontend (React)
   ↓ HTTP (REST)
MyExpenses.API
   ↓
MyExpenses.Application (CQRS)
   ↓
MyExpenses.Domain (DDD)
   ↓
MyExpenses.Infrastructure (EF Core / PostgreSQL)
```

---

## 🖥️ Frontend

### Tecnologias Utilizadas

* React
* TypeScript
* Vite
* Axios
* React Router DOM
* Zod (validação)

### Estrutura do Frontend

```text
src/
 ├── api/           # Comunicação com a API (.NET)
 ├── assets/        # Recursos estáticos
 ├── componentes/   # Componentes reutilizáveis
 ├── dtos/          # DTOs alinhados com a API
 └── pages/
     ├── forms/     # Páginas de cadastro/edição
     └── lists/     # Páginas de listagem
```

### ▶️ Como executar o Frontend

⚠️ **Passo obrigatório**

Antes de iniciar a aplicação React, é necessário instalar as dependências:

```bash
npm install
```

Sem esse comando, o projeto **não executa**, pois o diretório `node_modules` não será criado.

Após isso:

```bash
npm run dev
```

---

## ⚙️ Backend

O backend foi desenvolvido em **.NET 9**, utilizando **DDD + CQRS**, com separação clara de responsabilidades.

### Estrutura da Solução

```text
MyExpenses.API             # Controllers e configuração da API
MyExpenses.Application     # CQRS, Handlers, DTOs, AutoMapper
MyExpenses.Domain          # Domínio (Aggregates, VOs, Events)
MyExpenses.Infrastructure  # EF Core, Repositórios, Migrations
```

---

### 🧩 MyExpenses.API

* Camada de apresentação
* Controllers versionados (`v1`)
* Responsável apenas por receber requisições HTTP

📌 Possui `appsettings.json`, onde **a string de conexão deve ser configurada**.

---

### 🧩 MyExpenses.Application

* Implementação de **CQRS**:

  * Commands
  * Querys
  * Handlers
* DTOs organizados por contexto
* AutoMapper para mapeamentos
* Não depende da infraestrutura

---

### 🧩 MyExpenses.Domain

* Núcleo da aplicação
* Contém:

  * Aggregates (Categoria, Pessoa, Transação)
  * Value Objects
  * Domain Events e Handlers
  * Services de domínio

Essa camada é totalmente independente de frameworks.

---

### 🧩 MyExpenses.Infrastructure

Responsável pela persistência de dados.

#### Tecnologias

* PostgreSQL (local)
* Entity Framework Core

#### Diretórios relevantes

* `Contexts` → DbContext
* `Repositorys`
* `UnityOfWork`
* `Migrations`

---

## ⚠️ Configurações IMPORTANTES

### 🔗 String de Conexão

A string de conexão **DEVE ser configurada em dois locais**:

1. **API**

   * `MyExpenses.API/appsettings.json`

2. **Infrastructure**

   * Classe localizada no diretório `MyExpenses.Infrastructure/Core`

Se um desses pontos não for configurado corretamente, a aplicação **não funcionará**.

---

### 🗄️ Banco de Dados

* PostgreSQL **local** (não utiliza Docker)
* Nome do banco: **MyExpensesDB**

---

### 📦 Restore dos Pacotes (.NET)

⚠️ **Passo obrigatório**

Antes de executar a API, é necessário restaurar os pacotes NuGet **em todas as camadas da solução**.

O comando abaixo deve ser executado **em cada projeto**:

```bash
dotnet restore
```

Camadas obrigatórias:

* MyExpenses.API
* MyExpenses.Application
* MyExpenses.Domain
* MyExpenses.Infrastructure

Sem executar o `dotnet restore` em todas as camadas, a aplicação **não compila nem executa corretamente**.

---

### 🧱 Migrations

Após configurar a string de conexão e restaurar os pacotes, é obrigatório executar as migrations **a partir da camada de infraestrutura**.

⚠️ O comando abaixo deve ser executado no projeto **MyExpenses.Infrastructure**:

```bash
dotnet ef database update
```

Esse comando criará a estrutura do banco **MyExpensesDB** no PostgreSQL.

---

## ▶️ Como executar o Backend

1. Configurar a string de conexão (API e Infrastructure)
2. Executar o restore:

   ```bash
   dotnet restore
   ```
3. Executar as migrations:

   ```bash
   dotnet ef database update
   ```
4. Iniciar a API:

   ```bash
   dotnet run --project MyExpenses.API
   ```

---

## ✅ Considerações Finais

Este projeto foi desenvolvido com foco em:

* Organização arquitetural
* Boas práticas com DDD e CQRS
* Clareza de responsabilidades
* Facilidade de manutenção e evolução

O **MyExpenses** representa uma solução sólida e bem estruturada para fins de **avaliação técnica**.
