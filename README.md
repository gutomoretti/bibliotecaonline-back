# Biblioteca Online - API REST em .NET 8 com DDD

Sistema completo de gerenciamento de biblioteca desenvolvido em .NET 8 seguindo os princípios de Domain-Driven Design (DDD).

## 📚 Sobre o Projeto

Este projeto implementa uma API REST para gerenciamento de uma biblioteca virtual, permitindo o cadastro, consulta, atualização e exclusão de gêneros, autores e livros.

## 🏗️ Arquitetura

O projeto segue a arquitetura Domain-Driven Design (DDD) com as seguintes camadas:

- **Domain**: Contém as entidades de negócio e interfaces de repositório
- **Application**: DTOs, ViewModels e serviços de aplicação
- **Infrastructure**: Implementação dos repositórios com Entity Framework e MySQL
- **API**: Controllers RESTful com versionamento

## 🚀 Tecnologias Utilizadas

- **.NET 8** - Framework principal
- **Entity Framework Core** - ORM
- **MySQL** - Banco de dados
- **Pomelo.EntityFrameworkCore.MySql** - Provider MySQL para EF Core
- **AutoMapper** - Mapeamento de objetos
- **FluentValidation** - Validações
- **Swagger** - Documentação da API
- **xUnit** - Framework de testes

## 📋 Regras de Negócio

1. Um gênero pode possuir N livros
2. Um autor pode possuir N livros
3. Cada livro pertence a apenas um autor e um gênero
4. Implementação de soft delete (inativação) para todas as entidades
5. Validações de domínio com FluentValidation

## 🔧 Configuração do Banco de Dados

### MySQL
- **Servidor**: localhost:3306
- **Banco**: wafx
- **Usuário**: root
- **Senha**: 123456

### String de Conexão
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Port=3306;Database=wafx;User=root;Password=123456;"
}
```

## 📖 Endpoints da API

### Versão 1 (v1)

#### Gêneros
- `GET /api/v1/generos` - Lista todos os gêneros ativos
- `GET /api/v1/generos/{id}` - Obtém um gênero por ID
- `POST /api/v1/generos` - Cria um novo gênero
- `PUT /api/v1/generos/{id}` - Atualiza um gênero existente
- `DELETE /api/v1/generos/{id}` - Remove um gênero (soft delete)

#### Autores
- `GET /api/v1/autores` - Lista todos os autores ativos
- `GET /api/v1/autores/{id}` - Obtém um autor por ID
- `GET /api/v1/autores/buscar/{nome}` - Busca autores por nome
- `POST /api/v1/autores` - Cria um novo autor
- `PUT /api/v1/autores/{id}` - Atualiza um autor existente
- `DELETE /api/v1/autores/{id}` - Remove um autor (soft delete)

#### Livros
- `GET /api/v1/livros` - Lista todos os livros ativos
- `GET /api/v1/livros/{id}` - Obtém um livro por ID
- `GET /api/v1/livros/buscar/titulo/{titulo}` - Busca livros por título
- `GET /api/v1/livros/autor/{autorId}` - Busca livros por autor
- `GET /api/v1/livros/genero/{generoId}` - Busca livros por gênero
- `GET /api/v1/livros/ano/{ano}` - Busca livros por ano de publicação
- `POST /api/v1/livros` - Cria um novo livro
- `PUT /api/v1/livros/{id}` - Atualiza um livro existente
- `DELETE /api/v1/livros/{id}` - Remove um livro (soft delete)

## 🧪 Testes

O projeto inclui testes unitários para as entidades de domínio:

```bash
# Executar todos os testes
dotnet test

# Executar com cobertura
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

## 🚀 Como Executar

### Pré-requisitos
- .NET 8 SDK
- MySQL Server
- Visual Studio 2022 ou VS Code

### Passos

1. **Clone o repositório**
```bash
git clone https://github.com/gutomoretti/bibliotecaonline.git
cd BibliotecaOnline
```

2. **Configure o banco de dados**
- Crie o banco de dados `wafx` no MySQL
- Execute as migrations:
```bash
cd src/BibliotecaOnline.API
dotnet ef database update
```

3. **Execute a aplicação**
```bash
dotnet run
```

4. **Acesse a documentação Swagger**
- URL: `https://localhost:5001` ou `http://localhost:5000`

## 🧭 Migrations (passo a passo)

1. Instale a ferramenta do EF Core (se necessário)
```bash
dotnet tool install --global dotnet-ef
# ou, para atualizar
dotnet tool update --global dotnet-ef
```

2. Configure a conexão no `appsettings.json`
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Port=3306;Database=wafx;User=root;Password=123456;"
}
```

3. Crie o banco de dados `wafx` no MySQL (caso ainda não exista)
- Via MySQL Workbench (GUI), ou
- Via terminal:
```sql
CREATE DATABASE wafx CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
```

4. Gere a migration inicial
```bash
dotnet ef migrations add InitialCreate \
  -p src/BibliotecaOnline.Infrastructure \
  -s src/BibliotecaOnline.API \
  -o Data/Migrations
```

5. Atualize o banco de dados (aplica as migrations)
```bash
dotnet ef database update \
  -p src/BibliotecaOnline.Infrastructure \
  -s src/BibliotecaOnline.API
```

6. Criar novas migrations quando alterar o modelo
```bash
dotnet ef migrations add NomeDaMigration \
  -p src/BibliotecaOnline.Infrastructure \
  -s src/BibliotecaOnline.API \
  -o Data/Migrations
dotnet ef database update \
  -p src/BibliotecaOnline.Infrastructure \
  -s src/BibliotecaOnline.API
```

7. Remover a última migration (se ainda não aplicada ao banco)
```bash
dotnet ef migrations remove \
  -p src/BibliotecaOnline.Infrastructure \
  -s src/BibliotecaOnline.API
```

8. Verificação
- Tabela de histórico: `__EFMigrationsHistory`
- Tabelas criadas: `autores`, `generos`, `livros`
- Índices: `IX_generos_nome` (único), `IX_livros_isbn` (único), `IX_livros_autor_id`, `IX_livros_genero_id`

9. Troubleshooting
- Certifique-se de executar os comandos na raiz do repositório
- Garanta que `Program.cs` utiliza `builder.Configuration` para ler `appsettings`
- Verifique se o MySQL está rodando em `localhost:3306` e o usuário possui acesso
- Se trocar a senha/usuário, ajuste `appsettings.json`

## 📊 Estrutura do Projeto

```
BibliotecaOnline/
├── src/
│   ├── BibliotecaOnline.API/          # Camada de apresentação
│   ├── BibliotecaOnline.Application/    # DTOs e ViewModels
│   ├── BibliotecaOnline.Domain/        # Entidades e interfaces
│   └── BibliotecaOnline.Infrastructure/ # Repositórios e EF Core
├── tests/
│   └── BibliotecaOnline.Tests/         # Testes unitários
└── BibliotecaOnline.sln               # Arquivo de solução
```

## 📚 Exemplos de Uso

### Criar um Gênero
```json
POST /api/v1/generos
{
  "nome": "Ficção Científica",
  "descricao": "Livros de ficção científica e fantasia"
}
```

### Criar um Autor
```json
POST /api/v1/autores
{
  "nome": "Isaac Asimov",
  "biografia": "Escritor e professor de bioquímica americano",
  "dataNascimento": "1920-01-02",
  "nacionalidade": "Americano"
}
```

### Criar um Livro
```json
POST /api/v1/livros
{
  "titulo": "Fundação",
  "anoPublicacao": 1951,
  "autorId": 1,
  "generoId": 1,
  "isbn": "9780553293350",
  "numeroPaginas": 244,
  "editora": "Gnome Press",
  "sinopse": "Primeiro volume da série Fundação",
  "idioma": "Inglês"
}
```