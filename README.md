# Gerenciador de Tarefas API

Este projeto é uma API RESTful para gerenciamento de tarefas, desenvolvida como solução para um desafio do bootcamp .NET da [Digital Innovation One (DIO)](https://www.dio.me/). A aplicação permite criar, ler, atualizar, deletar e consultar tarefas, utilizando .NET 6, Entity Framework Core e SQL Server.

## Funcionalidades

- **CRUD completo** para tarefas (Criar, Ler, Atualizar, Deletar).
- **Consultas personalizadas** para buscar tarefas por:
  - Título
  - Data
  - Status (Pendente, Em Andamento, Finalizado)
- **Documentação de API** interativa com Swagger.
- **Persistência de dados** com Entity Framework Core e banco de dados SQL Server (LocalDB).

## Tecnologias Utilizadas

- **[.NET 6](https://dotnet.microsoft.com/en-us/download/dotnet/6.0)**: Framework principal para a construção da aplicação.
- **[ASP.NET Core](https://dotnet.microsoft.com/en-us/apps/aspnet)**: Para a criação da Web API.
- **[Entity Framework Core](https://docs.microsoft.com/pt-br/ef/core/)**: ORM para a comunicação com o banco de dados.
- **[SQL Server LocalDB](https://docs.microsoft.com/pt-br/sql/database-engine/configure-windows/sql-server-express-localdb)**: Sistema de gerenciamento de banco de dados utilizado para desenvolvimento.
- **[Swagger (Swashbuckle)](https://github.com/domaindrivendev/Swashbuckle.AspNetCore)**: Para documentação e teste interativo dos endpoints da API.

- ** Firebase Studio

## Estrutura do Projeto

O projeto está organizado da seguinte forma para manter uma arquitetura limpa e de fácil manutenção:

- `Controllers/`: Responsáveis por receber as requisições HTTP e retornar as respostas.
- `Context/`: Contém a classe `OrganizerContext` que gerencia a sessão com o banco de dados.
- `Enums/`: Contém os enums da aplicação, como `TodoStatus`.
- `Models/`: Contém as classes de entidade que representam as tabelas do banco de dados (ex: `TodoItem`).
- `Migrations/`: Contém os arquivos de migração gerados pelo Entity Framework Core.
- `appsettings.json`: Arquivo de configuração, incluindo a string de conexão do banco de dados.
- `Program.cs`: Arquivo principal de inicialização e configuração da aplicação.

## Endpoints da API

A API expõe os seguintes endpoints, com o prefixo base `/Todo`:

| Verbo  | Endpoint                  | Parâmetro(s) | Descrição                               |
|--------|---------------------------|--------------|-------------------------------------------|
| `GET`    | `/Todo/{id}`              | `id` (int)   | Obtém uma tarefa específica pelo seu ID.  |
| `GET`    | `/Todo/GetAll`            | N/A          | Lista todas as tarefas cadastradas.       |
| `GET`    | `/Todo/GetByTitle`        | `title` (string) | Busca tarefas cujo título contém o texto. |
| `GET`    | `/Todo/GetByDate`         | `date` (date)  | Busca tarefas em uma data específica.     |
| `GET`    | `/Todo/GetByStatus`       | `status` (enum)| Busca tarefas por status.                 |
| `POST`   | `/Todo`                   | [Body]       | Cria uma nova tarefa.                     |
| `PUT`    | `/Todo/{id}`              | `id` (int), [Body] | Atualiza uma tarefa existente.            |
| `DELETE` | `/Todo/{id}`              | `id` (int)   | Deleta uma tarefa existente.              |

**Exemplo de Body (JSON) para `POST` e `PUT`:**
```json
{
  "title": "Estudar .NET",
  "description": "Finalizar o desafio da DIO.",
  "date": "2025-08-31T01:45:00Z",
  "status": "InProgress"
}