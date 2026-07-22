# PDVnet Controle de Caixa



Sistema desktop desenvolvido como desafio técnico para controle de movimentações de caixa.



## Funcionalidades



- Cadastro de movimentações de entrada e saída

- Listagem de movimentações

- Edição de movimentações

- Exclusão lógica de movimentações, preservando o histórico dos registros

- Cálculo do saldo atual

- Total de movimentações

- Alerta de saldo mínimo configurável

- Filtros por período, tipo e categoria

- Validação dos dados informados



## Tecnologias utilizadas



- C#

- .NET 10

- WPF

- SQL Server

- Microsoft.Data.SqlClient



## Arquitetura



O projeto foi dividido em quatro camadas:



- **UI:** responsável pela interface gráfica e interação com o usuário.

- **Business:** responsável pelas regras de negócio e validações.

- **Data:** responsável pelo acesso ao banco de dados e execução das consultas SQL.

- **Model:** responsável pela representação dos dados utilizados pela aplicação.



O fluxo principal da aplicação segue:



UI → Business → Data → SQL Server

## Pré-requisitos

Para executar o projeto, é necessário possuir:

- Visual Studio com suporte ao desenvolvimento .NET Desktop
- .NET 10
- SQL Server Express
- SQL Server Management Studio (SSMS), recomendado para criação e consulta do banco



## Configuração do banco de dados



1. Certifique-se de possuir o SQL Server instalado.

2. Abra o SQL Server Management Studio (SSMS).

3. Localize o arquivo:


  `PDVnet.ControleCaixa.Data/Scripts/CreateDatabase.sql`



4. Execute o script no SQL Server.



O script cria, caso ainda não existam:



- Banco de dados `PDVnetControleCaixa`

- Tabela `MovimentacaoCaixa`

- Constraints de validação para valor e tipo da movimentação



A configuração da conexão com o banco de dados está localizada no arquivo:

`PDVnet.ControleCaixa.UI/App.config`

Por padrão, a aplicação utiliza a instância:

`.\SQLEXPRESS`

Caso sua instância do SQL Server possua outro nome, altere a propriedade `Server` na ConnectionString do arquivo `App.config`.

Exemplo:

`Server=.\SQLEXPRESS;Database=PDVnetControleCaixa;Integrated Security=True;TrustServerCertificate=True;`


## Como executar o projeto

1. Clone ou baixe este repositório.

2. Abra o arquivo de solução:

   `PDVnet.ControleCaixa.slnx`

   no Visual Studio.

3. Restaure os pacotes NuGet da solução.

   Também é possível realizar a restauração pelo terminal:

   `dotnet restore PDVnet.ControleCaixa.slnx`

4. Verifique se o SQL Server Express está em execução.

5. Execute o script:

   `PDVnet.ControleCaixa.Data/Scripts/CreateDatabase.sql`

   caso o banco ainda não tenha sido criado.

6. Verifique a ConnectionString no arquivo:

   `PDVnet.ControleCaixa.UI/App.config`

7. Defina `PDVnet.ControleCaixa.UI` como projeto de inicialização.

8. Compile a solução.

9. Execute a aplicação.



## Estrutura do banco de dados



A tabela `MovimentacaoCaixa` possui os seguintes campos:



- `Id`: identificador único da movimentação.

- `Descricao`: descrição obrigatória da movimentação.

- `Tipo`: identifica Entrada (`1`) ou Saída (`2`).

- `Categoria`: categoria opcional da movimentação.

- `Valor`: valor da movimentação, obrigatoriamente maior que zero.

- `DataMovimento`: data e hora geradas automaticamente no cadastro.

- `Status`: indica se o registro está ativo (`1`) ou inativo (`0`), sendo utilizado para exclusão lógica.

