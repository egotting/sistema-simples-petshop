# 🐾 Sistema de Gerenciamento de Petshop

Este projeto é uma **API RESTful** para gerenciamento de clientes, pets e agendamentos em um petshop.
Ele foi desenvolvido utilizando **.NET + Entity Framework Core**, com banco de dados **PostgreSQL** via Docker Compose,
e documentação interativa via Swagger UI.
---

## 🛠️ Tecnologias utilizadas

- .NET 8
- Entity Framework Core
- PostgreSQL
- Docker Compose
- Swagger UI

---

# 🚀 Funcionalidades

### 👤 Clientes

- Criar cliente
- Listar todos os clientes
- Buscar cliente por ID
- Atualizar cliente
- Excluir cliente

### 🐕 Pets

- Cadastrar pet vinculado a um cliente
- Listar pets de um cliente específico

### 📅 Agendamentos

- Criar agendamento (apenas em datas futuras)
- Listar todos os agendamentos
- Alterar status do agendamento (AGENDADO, CONCLUIDO, CANCELADO)

### 🌱 Seed inicial

##### Ao rodar a aplicação, serão criados automaticamente:

- Cliente: João Silva
- Pet: Rex (cachorro)
- Agendamento: banho, status AGENDADO

### 📖 Swagger

- Disponível em: /swagger
- Todos os endpoints estão documentados com exemplos
- É possível executar chamadas diretamente pela interface do Swagger UI

---

## 🐳 Como rodar o projeto

##### Primeiro faça as migrations:

```bash
    dotnet-ef migrations add InitialMigrations -o domain/data/Migrations
```

##### Após isso rode o docker:

```bash
    docker compose up -d --build
```

Com o auxílio do arquivo de injeção automática de migrações,
você não precisará se preocupar em aplicar as migrações manualmente.

##### A configuração está localizada em:

```
domain/data/Extension/MigrationsExtensions.cs
```

##### A API estará disponivel em:

👉 http://localhost:9999/swagger/index.html

````
