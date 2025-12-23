# API Empresas
Desenvolvido para a disciplina a de Arquitetura e Desenvolvimento de APIs - Web APIs
Aluna: Ana Gabriela Brasil Fraiz
RU: 4877350

Este projeto consiste no desenvolvimento de uma **API RESTful** utilizando **C# e ASP.NET Core (.NET 8)**, com o objetivo de aplicar os conceitos aprendidos em aula, na disciplina.

A API realiza o cadastro, consulta, atualização e exclusão (CRUD) de **Empresas** e **Funcionarios**, utilizando o Entity Framework Core para a persistência de dados no **SQLite**.


##Tecnoligias Utilizadas
- C#
- .NET8 (ASP.NET Core Web API)
- Entity Framework Core
- SQLite
- Swagger (OpenApi)

##Funcionalidades da API
###Empresas
- Cadastrar empresa
- Lsitar todas as empresas
- Consultar empresa por ID
- Atualizar empresa
- Exlcuir empresa

###Funcionários
- Cadastrar funcionário (vinculado a uma empresa)
- Listar todos os funcionários
- Consultar funcionário por ID
- Atualizar funcionário
- Excluir Funcionário

## ▶️ Como executar o projeto

### 📋 Pré-requisitos

Antes de iniciar, verifique se você possui instalado:

- **.NET SDK 8.0** ou superior  
https://dotnet.microsoft.com/download
---

### Clonar ou extrair o projeto

Caso o projeto esteja em `.zip`, extraia os arquivos e navegue até a pasta raiz onde se encontra o arquivo:

```bash
ApiEmpresas.csproj
```

### Restaurar dependências

No terminal, dentro da pasta raiz do projeto (onde está o arquivo `ApiEmpresas.csproj`), execute:

```bash
dotnet restore
```

### Criar o banco de dados (SQLite)

O projeto utiliza **SQLite**, não sendo necessária a instalação de um banco de dados externo.

Para criar o banco de dados e as tabelas, execute os comandos abaixo no terminal, dentro da pasta do projeto:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### Executar a aplicação

Para iniciar a aplicação, execute o comando abaixo no terminal, dentro da pasta raiz do projeto:

```bash
dotnet run
```

No terminal será exibida a porta em que a API está sendo executada, por exemplo:

```bash
Now listening on: http://localhost:5000
```

Com a aplicação em execução, a API estará disponível para uso.

### Acessar o Swagger

Com a aplicação em execução, abra o navegador e acesse:

http://localhost:5000/swagger


O Swagger permite:

- Visualizar todos os endpoints disponíveis
- Testar operações de CRUD para Empresas e Funcionários
- Ver os contratos da API de forma interativa

### Encerrar a aplicação

Para finalizar a execução da aplicação, pressione:

```bash
Ctrl + C
```