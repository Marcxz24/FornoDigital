# FornoDigital - Backend

Backend do **FornoDigital**, sistema de gestão desenvolvido para padarias, mercearias e pequenos estabelecimentos comerciais.

O backend disponibiliza uma API REST responsável pelas regras de negócio, processamento das operações, persistência de dados e comunicação com o frontend.

A solução utiliza **ASP.NET Core 10, C#, Entity Framework Core 10 e SQLite**, seguindo os princípios da **Clean Architecture**.

---

## 1. Tecnologias utilizadas

| Tecnologia | Finalidade |
|---|---|
| C# | Linguagem principal |
| .NET 10 | Plataforma de desenvolvimento |
| ASP.NET Core 10 | Construção da API REST |
| Entity Framework Core 10 | Mapeamento objeto-relacional |
| SQLite | Banco de dados relacional |
| ASP.NET Core Identity | Contas de acesso, hash de senhas, funções e bloqueio por tentativas |
| Swagger / OpenAPI | Documentação e testes dos endpoints |
| Dependency Injection | Injeção de dependências |
| Clean Architecture | Organização das responsabilidades e dependências |

---

## 2. Arquitetura do projeto

O backend utiliza Clean Architecture, dividindo a solução em quatro projetos independentes por responsabilidade.

```text
FornoDigital.BackEnd/
│
├── FornoDigital.BackEnd.slnx
│
├── src/
│   │
│   ├── FornoDigitalDomain/
│   │
│   ├── FornoDigitalApplication/
│   │
│   ├── FornoDigitalInfrastructure/
│   │
│   └── FornoDigitalApi/
│
└── tests/
    │
    └── FornoDigital.Tests/
```

O projeto `tests/FornoDigital.Tests` contém os testes automatizados (xUnit) das regras de negócio.

### Responsabilidades das camadas

| Projeto | Responsabilidade |
|---|---|
| FornoDigitalDomain | Entidades, regras de negócio, enums e contratos de repositório |
| FornoDigitalApplication | Casos de uso, Commands, Queries, Handlers e contratos de autenticação |
| FornoDigitalInfrastructure | EF Core, SQLite, Identity, configurações, migrations e repositórios concretos |
| FornoDigitalApi | Controllers, contratos HTTP, autenticação, autorização, Swagger e composição da aplicação |

### Direção das dependências

```text
                  FornoDigitalApi
                   /           \
                  /             \
                 v               v
 FornoDigitalApplication   FornoDigitalInfrastructure
                 \               /
                  \             /
                   v           v
                  FornoDigitalDomain
```

As camadas externas dependem das abstrações e regras definidas nas camadas internas.

O Domain não depende de Application, Infrastructure ou API.

A Application utiliza as entidades e contratos do Domain, sem conhecer os detalhes de persistência.

A Infrastructure implementa os contratos definidos pelo domínio.

A API realiza a composição das dependências e disponibiliza os recursos por HTTP.

---

# 3. FornoDigitalDomain - Domínio

Diretório:

`src/FornoDigitalDomain/`

O Domain representa o núcleo do sistema.

É responsável por concentrar as entidades, regras de negócio, enumerações e contratos que representam os conceitos do FornoDigital.

Essa camada deve permanecer independente de banco de dados, framework web e tecnologias externas.

## Estrutura

```text
FornoDigitalDomain/
│
├── Common/
│   └── EntityBase.cs
│
├── Entities/
│   ├── Clientes/
│   │   └── Cliente.cs
│   │
│   ├── Funcionarios/
│   │   └── Funcionario.cs
│   │
│   ├── Produtos/
│   │   ├── Produto.cs
│   │   └── CodigoBarrasProduto.cs.cs
│   │
│   └── Vendas/
│       ├── Venda.cs
│       └── ItemVenda.cs
│
├── Enums/
│   ├── Produtos/
│   │   └── UnidadeMedidaProduto.cs
│   │
│   └── Vendas/
│       ├── FormaPagamento.cs
│       └── StatusVenda.cs
│
└── Repositories/
    ├── Clientes/
    │   └── IClienteRepository.cs
    │
    ├── Funcionarios/
    │   └── IFuncionarioRepository.cs
    │
    ├── Produtos/
    │   └── IProdutoRepository.cs
    │
    └── Vendas/
        └── IVendaRepository.cs
```

### 3.1. Common

Contém elementos comuns utilizados por diferentes entidades.

#### EntityBase.cs

Classe base abstrata das entidades.

Centraliza propriedades comuns:

- `Id`: identificador único do tipo GUID.
- `DataCriacao`: data de criação do registro.
- `DataAtualizacao`: data da última atualização.
- `CriadoPorFuncionarioId`: funcionário que criou o registro.
- `AtualizadoPorFuncionarioId`: funcionário que realizou a última alteração.

Os campos de autoria não são preenchidos pelas entidades: o `AuditoriaInterceptor` da Infrastructure os preenche automaticamente a partir do usuário autenticado. Registros anteriores à autenticação permanecem com autoria nula.

Também disponibiliza o comportamento protegido `RegistrarAtualizacao()`, utilizado pelas entidades para atualizar sua data de modificação.

A utilização de uma classe base evita repetição de propriedades e comportamentos comuns.

### 3.2. Entities

Contém as entidades que representam os conceitos do negócio.

Cada funcionalidade possui seu próprio diretório.

#### Clientes

`Entities/Clientes/Cliente.cs`

Representa os clientes cadastrados no sistema.

Contém informações cadastrais, CPF, contato e endereço.

A entidade encapsula as alterações de seus dados por meio de métodos próprios, evitando alterações diretas em suas propriedades.

#### Funcionários

`Entities/Funcionarios/Funcionario.cs`

Representa as pessoas que trabalham no estabelecimento.

Contém nome, CPF (opcional e único, com validação dos dígitos verificadores), telefone, e-mail, cargo, data de contratação e situação (ativo ou inativo).

A entidade não guarda senhas nem permissões: os dados de acesso ficam no ASP.NET Core Identity, vinculados ao funcionário.

Funcionários não são excluídos; são desativados, preservando o histórico de autoria das operações.

#### Produtos

`Entities/Produtos/Produto.cs`

Representa os produtos comercializados pelo estabelecimento.

Contém informações como:

- Nome e descrição.
- Preço de venda.
- Unidade de medida.
- Disponibilidade.
- Marcação de favorito (`Favorito`), usada para destacar produtos na Visão Geral. A marcação vale para toda a loja, e não por funcionário.
- Informações de estoque conforme o modelo atual.

`Entities/Produtos/CodigoBarrasProduto.cs.cs`

Representa o código de barras associado ao produto.

Permite organizar os códigos vinculados ao cadastro do produto sem misturar essa responsabilidade com a lógica de persistência.

#### Vendas

`Entities/Vendas/Venda.cs`

Representa a venda realizada no estabelecimento.

É responsável por manter os itens da venda e controlar os valores da operação.

Concentra comportamentos relacionados à inclusão de itens e aos cálculos da venda.

`Entities/Vendas/ItemVenda.cs`

Representa uma ocorrência de produto dentro de uma venda.

Armazena informações próprias da operação, como produto associado, quantidade, valor unitário e subtotal.

Cada instância de `ItemVenda` pertence a uma única venda.

Um mesmo produto pode aparecer em diversas vendas, mas cada ocorrência deve possuir seu próprio registro de item.

Essa separação preserva o histórico da transação e evita compartilhar a mesma instância de item entre vendas diferentes.

A venda guarda a origem de cada desconto (`DescontoCupom`, `DescontoPontos` e o desconto manual, calculado pela diferença), o código do cupom, os pontos resgatados e ganhos e a `ChaveIdempotencia`, que impede registrar a mesma venda duas vezes. O item guarda a oferta aplicada (`OfertaId`) e o preço de tabela no momento da venda (`PrecoOriginal`), preservando o histórico mesmo que o preço do produto mude depois.

#### Entregas

- `Entregas/Entrega.cs`: entrega de uma venda, com endereço e contato próprios (cópia; não altera o cadastro do cliente) e o bairro normalizado para agrupamentos. Controla as transições de status: Pendente → Em andamento → Concluída, e Pendente ou Em andamento → Cancelada (com motivo). Concluída e Cancelada são finais.
- `Entregas/Entregador.cs`: pessoa que faz as entregas. Não possui login; é ativada ou desativada, nunca excluída.

#### Fidelidade

- `Fidelidade/MovimentacaoPontos.cs`: cada crédito ou débito de pontos (acúmulo na compra, resgate na compra e ajuste manual com justificativa). O histórico não é alterado nem excluído.
- `Fidelidade/PoliticaFidelidade.cs`: regras do programa em um único lugar (pontos por real, mínimo e valor do resgate, limite do resgate por compra). Para mudar a regra, altere `PoliticaFidelidade.Padrao`.
- `Clientes/Cliente.cs` passou a ter `SaldoPontos`, atualizado somente pela infraestrutura junto com cada movimentação.

#### Ofertas

- `Ofertas/Oferta.cs`: preço promocional de um produto em um período, com limite total e limite por cliente opcionais. Calcula a situação (Agendada, Ativa, Esgotada, Encerrada, Cancelada) e quantas unidades do pedido recebem o preço promocional.

#### Cupons

- `Cupons/Cupom.cs`: código único (gravado em maiúsculas), desconto em valor fixo ou percentual (com desconto máximo opcional), compra mínima, validade e limites total e por cliente. Valida o uso e calcula o desconto.
- `Cupons/UtilizacaoCupom.cs`: histórico de cada uso do cupom em uma venda.

### 3.3. Enums

Contém enumerações utilizadas pelo domínio.

#### Produtos

- `UnidadeMedidaProduto.cs`: define as unidades de medida utilizadas nos produtos.

#### Vendas

- `FormaPagamento.cs`: representa as formas de pagamento disponíveis.
- `StatusVenda.cs`: representa os estados possíveis de uma venda.

#### Entregas, fidelidade, ofertas e cupons

- `StatusEntrega.cs`: Pendente (1), Em andamento (2), Concluída (3), Cancelada (4).
- `TipoMovimentacaoPontos.cs`: Acúmulo (1), Resgate (2), Ajuste manual (3). Os valores Estorno (4) e Expiração (5) estão reservados e ainda não são usados.
- `SituacaoOferta.cs`: Agendada (1), Ativa (2), Encerrada (3), Cancelada (4), Esgotada (5).
- `TipoDescontoCupom.cs`: Valor fixo (1), Percentual (2).
- `SituacaoCupom.cs`: Ativo (1), Agendado (2), Expirado (3), Esgotado (4), Inativo (5).

O uso de enums evita a utilização de valores arbitrários para informações que possuem opções previamente definidas.

### 3.4. Repositories

Contém as interfaces dos repositórios.

São contratos que definem quais operações de persistência a aplicação precisa realizar.

Exemplos:

- `IClienteRepository`
- `IFuncionarioRepository`
- `IProdutoRepository`
- `IVendaRepository`
- `IEntregaRepository` e `IEntregadorRepository`
- `IMovimentacaoPontosRepository`
- `IOfertaRepository`
- `ICupomRepository`

As interfaces não devem conter detalhes de EF Core ou SQLite.

As implementações concretas ficam na camada Infrastructure.

---

# 4. FornoDigitalApplication - Aplicação

Diretório:

`src/FornoDigitalApplication/`

A Application representa a camada responsável por executar os casos de uso do sistema.

Ela coordena as operações entre os dados recebidos, as entidades do domínio e os contratos de repositório.

Não deve conter código específico de banco de dados, SQL ou controllers HTTP.

A organização é feita por funcionalidade e caso de uso.

Cada operação possui seus próprios objetos de entrada e Handler responsável por executar o fluxo.

## Estrutura

```text
FornoDigitalApplication/
│
├── Autenticacao/
│   ├── FuncoesAcesso.cs
│   ├── ClaimsAcesso.cs
│   ├── IUsuarioAtual.cs
│   ├── IServicoIdentidade.cs
│   ├── DadosContaAcesso.cs
│   ├── ResultadoLogin.cs
│   └── ResultadoOperacaoIdentidade.cs
│
├── Clientes/
│   ├── CadastrarCliente/
│   ├── EditarCliente/
│   ├── ExcluirCliente/
│   ├── ListarCliente/
│   └── ListarClientesPaginado/
│
├── Common/
│   └── Paginacao/
│
├── Funcionarios/
│   ├── Comum/
│   ├── AlterarStatusFuncionario/
│   ├── CadastrarFuncionario/
│   ├── CriarContaFuncionario/
│   ├── DefinirFuncoesFuncionario/
│   ├── EditarFuncionario/
│   ├── ListarFuncionariosPaginado/
│   ├── ObterFuncionario/
│   └── RedefinirSenhaFuncionario/
│
├── Produtos/
│   ├── AlterarDisponibilidadeProduto/
│   ├── AlterarFavoritoProduto/
│   ├── CadastrarProduto/
│   ├── EditarProduto/
│   ├── ListarProdutos/
│   ├── ListarProdutosFavoritos/
│   ├── ListarProdutosPaginado/
│   └── RemoverCodigoBarrasProduto/
│
└── Vendas/
    ├── ListarVendas/
    ├── ObterIndicadoresVendas/
    ├── ObterVenda/
    └── RegistrarVenda/
```

### 4.1. Commands

Commands representam solicitações de operações que modificam o estado do sistema.

Exemplos:

- Cadastrar cliente.
- Editar produto.
- Excluir cliente.
- Registrar venda.
- Alterar disponibilidade de produto.
- Marcar ou desmarcar produto como favorito.

Cada Command transporta os dados necessários para executar determinada operação.

### 4.2. Queries

Queries representam solicitações de consulta.

São utilizadas quando o objetivo é obter informações sem executar uma operação de alteração.

Exemplos:

- Listar clientes.
- Listar produtos.
- Listar vendas.
- Obter uma venda específica.

### 4.3. Handlers

Handlers são responsáveis por executar os Commands e Queries.

Eles recebem as dependências necessárias por meio de injeção de dependência e coordenam o fluxo da operação.

Por exemplo, no cadastro de clientes:

1. Recebem os dados do Command.
2. Verificam as condições necessárias para o cadastro.
3. Criam a entidade `Cliente`.
4. Utilizam o contrato `IClienteRepository`.
5. Solicitam a persistência do registro.

No registro de vendas:

1. Recebem os dados da venda.
2. Consultam os produtos por meio do repositório.
3. Utilizam os dados oficiais do cadastro dos produtos.
4. Criam os itens da venda.
5. Criam a entidade `Venda`.
6. Aplicam as regras e cálculos do domínio.
7. Persistem a venda por meio do repositório.

A Application não precisa conhecer como o repositório realiza a persistência.

### 4.4. Organização por funcionalidade

#### Clientes

| Caso de uso | Responsabilidade |
|---|---|
| CadastrarCliente | Cadastro de clientes |
| EditarCliente | Alteração dos dados cadastrais |
| ExcluirCliente | Exclusão de clientes |
| ListarCliente | Consulta e listagem de clientes |
| ListarClientesPaginado | Listagem paginada com busca e ordenação |

#### Produtos

| Caso de uso | Responsabilidade |
|---|---|
| CadastrarProduto | Cadastro de produtos |
| EditarProduto | Alteração dos dados dos produtos |
| ListarProdutos | Consulta e listagem do catálogo |
| ListarProdutosPaginado | Listagem paginada com busca, filtro e ordenação |
| AlterarDisponibilidadeProduto | Alteração da disponibilidade do produto |
| AlterarFavoritoProduto | Marca ou desmarca o produto como favorito |
| ListarProdutosFavoritos | Lista os produtos favoritos em ordem alfabética, para o painel da Visão Geral |
| RemoverCodigoBarrasProduto | Remoção de código de barras associado |

#### Vendas

| Caso de uso | Responsabilidade |
|---|---|
| RegistrarVenda | Registro de uma venda |
| ObterVenda | Consulta de uma venda específica |
| ListarVendas | Consulta e listagem de vendas |
| ObterIndicadoresVendas | Indicadores e gráficos de vendas por período |
| CalcularVenda | Prévia dos valores da venda (ofertas, cupom, desconto manual, pontos e total), sem gravar |

`Vendas/Precificacao/ServicoPrecificacaoVenda.cs` concentra o cálculo da venda e é usado tanto pela prévia (`CalcularVenda`) quanto pelo registro (`RegistrarVenda`). Assim, o valor exibido no caixa e o valor gravado seguem exatamente a mesma regra, e o frontend não calcula preços.

#### Entregas e entregadores

| Caso de uso | Responsabilidade |
|---|---|
| ListarEntregasPaginado | Listagem com busca, filtros (status, bairro, entregador, cliente, período) e ordenação |
| ObterResumoEntregas | Quantidade de entregas por bairro e por entregador, por status |
| ObterEntregaDaVenda | Entrega vinculada a uma venda |
| AtualizarStatusEntrega | Iniciar, concluir ou cancelar (com motivo) |
| AtribuirEntregador | Definir ou trocar o entregador |
| CadastrarEntregador, EditarEntregador, AlterarStatusEntregador, ListarEntregadores | Cadastro de entregadores |

#### Fidelidade

| Caso de uso | Responsabilidade |
|---|---|
| ListarClientesFidelidade | Clientes com saldo de pontos, paginado |
| ObterExtratoFidelidade | Saldo e movimentações do cliente |
| AjustarPontos | Crédito ou débito manual com justificativa |

#### Ofertas e cupons

| Caso de uso | Responsabilidade |
|---|---|
| CadastrarOferta, EditarOferta, CancelarOferta | Gestão das ofertas do dia |
| ListarOfertasPaginado, ListarOfertasVigentes | Consulta das ofertas (todas ou somente as ativas) |
| CadastrarCupom, EditarCupom, AlterarStatusCupom | Gestão dos cupons |
| ListarCuponsPaginado, ListarUtilizacoesCupom | Consulta dos cupons e do histórico de uso |

#### Transações

`Common/Transacoes/IUnidadeDeTrabalho.cs` executa várias gravações em uma única transação. É usado no registro da venda e no ajuste de pontos.

#### Funcionários

| Caso de uso | Responsabilidade |
|---|---|
| CadastrarFuncionario | Cadastro do funcionário, com criação opcional da conta de acesso na mesma transação |
| EditarFuncionario | Alteração dos dados cadastrais |
| ListarFuncionariosPaginado | Listagem paginada com busca, filtro de situação e ordenação |
| ObterFuncionario | Consulta de um funcionário e da situação da sua conta |
| AlterarStatusFuncionario | Ativação e desativação (encerra as sessões abertas ao desativar) |
| CriarContaFuncionario | Criação da conta de acesso de um funcionário já cadastrado |
| DefinirFuncoesFuncionario | Alteração das funções de acesso |
| RedefinirSenhaFuncionario | Definição de senha temporária para outro funcionário |

#### Autenticação

A pasta `Autenticacao/` contém os nomes oficiais das funções (`FuncoesAcesso`) e os contratos usados pelos casos de uso:

- `IServicoIdentidade`: login, logout, troca de senha, contas, funções e encerramento de sessões. Implementado na Infrastructure com o ASP.NET Core Identity.
- `IUsuarioAtual`: identifica o funcionário autenticado na requisição. Implementado na API.

A Application não conhece o Identity nem o HTTP; conhece apenas esses contratos.

**Importante:** os Handlers são implementações próprias do projeto. A organização atual não utiliza MediatR como mecanismo de despacho de Commands e Queries.

---

# 5. FornoDigitalInfrastructure - Infraestrutura

Diretório:

`src/FornoDigitalInfrastructure/`

A Infrastructure é responsável pelos detalhes técnicos de persistência e comunicação com recursos externos.

No FornoDigital, sua principal responsabilidade é implementar o acesso ao SQLite utilizando Entity Framework Core 10.

## Estrutura

```text
FornoDigitalInfrastructure/
│
├── Configurations/
│   ├── Clientes/
│   │   └── ClienteConfiguration.cs
│   │
│   ├── Comum/
│   │   └── AutoriaConfiguration.cs
│   │
│   ├── Converters/
│   │   ├── DecimalToCentsConverter.cs
│   │   └── UtcDateTimeConverter.cs
│   │
│   ├── Funcionarios/
│   │   └── FuncionarioConfiguration.cs
│   │
│   ├── Identidade/
│   │   └── UsuarioAplicacaoConfiguration.cs
│   │
│   ├── Produtos/
│   │   └── ProdutoConfiguration.cs
│   │
│   └── Vendas/
│       ├── ItemVendaConfiguration.cs
│       └── VendaConfiguration.cs
│
├── Data/
│   ├── FornoDigitalDbContext.cs
│   └── Interceptadores/
│       └── AuditoriaInterceptor.cs
│
├── Identidade/
│   ├── UsuarioAplicacao.cs
│   ├── ServicoIdentidade.cs
│   ├── FabricaClaimsUsuario.cs
│   ├── DescritorErrosIdentidade.cs
│   ├── InicializadorIdentidade.cs
│   └── OpcoesAdministradorInicial.cs
│
├── Migrations/
│
└── Repositories/
    ├── Clientes/
    │   ├── ClienteRepository.cs
    │   └── ClienteConsultaRepository.cs
    │
    ├── Comum/
    │   └── PadraoBusca.cs
    │
    ├── Funcionarios/
    │   ├── FuncionarioRepository.cs
    │   └── FuncionarioConsultaRepository.cs
    │
    ├── Produtos/
    │   ├── ProdutoRepository.cs
    │   └── ProdutoConsultaRepository.cs
    │
    └── Vendas/
        └── VendaRepository.cs
```

### 5.1. Data

Contém o contexto do Entity Framework Core.

#### FornoDigitalDbContext.cs

Representa a sessão de acesso ao banco de dados.

É responsável por:

- Expor os conjuntos de entidades por meio de `DbSet`.
- Configurar o modelo de persistência.
- Aplicar as configurações das entidades.
- Gerenciar as operações realizadas pelo Entity Framework Core.

O contexto utiliza SQLite como provedor de banco de dados.

Herda de `IdentityDbContext<UsuarioAplicacao, IdentityRole<Guid>, Guid>`, para que as tabelas do ASP.NET Core Identity (`AspNetUsers`, `AspNetRoles`, `AspNetUserRoles` e relacionadas) fiquem no mesmo banco SQLite.

#### Interceptadores/AuditoriaInterceptor.cs

Antes de cada `SaveChanges`, preenche `CriadoPorFuncionarioId` nas inclusões e `AtualizadoPorFuncionarioId` nas alterações, usando o funcionário autenticado. Assim nenhum caso de uso precisa repetir essa lógica.

### 5.2. Configurations

Contém as configurações de mapeamento das entidades para o banco de dados.

As classes implementam `IEntityTypeConfiguration<TEntity>`.

Essa abordagem permite manter as configurações do EF Core separadas das entidades de domínio.

#### Clientes

`ClienteConfiguration.cs`

Define o mapeamento da entidade Cliente, incluindo propriedades, tamanhos, obrigatoriedade, chave primária e índice de CPF.

#### Produtos

`ProdutoConfiguration.cs`

Define o mapeamento da entidade Produto e suas propriedades.

#### Vendas

`VendaConfiguration.cs`

Define o mapeamento da entidade Venda.

`ItemVendaConfiguration.cs`

Define o mapeamento dos itens da venda e seus relacionamentos.

#### Entregas, fidelidade, ofertas e cupons

| Configuração | Tabela | Observações |
|---|---|---|
| `EntregaConfiguration.cs` | `Entregas` | Índice único por venda; índices de status, data, bairro normalizado e entregador |
| `EntregadorConfiguration.cs` | `Entregadores` | Índice por nome |
| `MovimentacaoPontosConfiguration.cs` | `Movimentacoes_Pontos` | Sem chave estrangeira para o cliente (a exclusão de clientes continua funcionando e o histórico é preservado); impede dois acúmulos ou dois resgates para a mesma venda |
| `OfertaConfiguration.cs` | `Ofertas` | Quantidades em milésimos (inteiros); índice por produto e período |
| `CupomConfiguration.cs` | `Cupons` | Código único |
| `UtilizacaoCupomConfiguration.cs` | `Utilizacoes_Cupom` | Uma utilização por venda; índice por cupom e cliente |

As configurações existentes ganharam: em `Vendas`, as colunas `Desconto_Cupom`, `Desconto_Pontos`, `Codigo_Cupom`, `Pontos_Resgatados`, `Pontos_Ganhos` e `Chave_Idempotencia` (única); em `Itens_Venda`, `Oferta_Id` e `Preco_Original`; em `Clientes`, `Saldo_Pontos`. O saldo de pontos, a quantidade vendida das ofertas e a quantidade de usos dos cupons não são gravados pelo `Update` das entidades: só mudam pelas instruções atômicas dos repositórios.

#### Funcionários e Identidade

`FuncionarioConfiguration.cs` define a tabela `Funcionarios`, com CPF único e índice da listagem.

`UsuarioAplicacaoConfiguration.cs` complementa a tabela `AspNetUsers` com o vínculo ao funcionário (`Funcionario_Id`, único, com exclusão restrita) e a obrigação de troca de senha (`Deve_Trocar_Senha`).

#### Comum

`AutoriaConfiguration.cs` mapeia as colunas de autoria (`Criado_Por_Funcionario_Id` e `Atualizado_Por_Funcionario_Id`) com o padrão de nomes do banco. Vendas guardam apenas quem registrou; itens de venda herdam a autoria da venda.

### 5.3. Converters

Contém conversores responsáveis por adaptar os tipos utilizados pelo domínio aos formatos de armazenamento.

#### DecimalToCentsConverter.cs

Realiza a conversão de valores decimais para centavos inteiros na persistência.

Essa estratégia evita utilizar ponto flutuante para representar valores monetários no banco de dados.

#### DecimalToMilesimosConverter.cs

Grava quantidades com até três casas decimais como inteiros (milésimos). Usado nas quantidades das ofertas para permitir somar e comparar no banco de forma atômica.

#### UtcDateTimeConverter.cs

Centraliza a conversão de valores de data e hora para o padrão UTC utilizado pelo sistema.

### 5.4. Identidade

Implementação da autenticação com o ASP.NET Core Identity.

| Arquivo | Responsabilidade |
|---|---|
| `UsuarioAplicacao.cs` | Conta de acesso (login e hash da senha), vinculada a um funcionário |
| `ServicoIdentidade.cs` | Implementa `IServicoIdentidade`: login com bloqueio, verificação de funcionário inativo, contas, funções, senhas e sessões |
| `FabricaClaimsUsuario.cs` | Monta as informações do cookie de sessão (funcionário, nome, funções e troca de senha pendente) |
| `DescritorErrosIdentidade.cs` | Traduz para o português as mensagens do Identity |
| `InicializadorIdentidade.cs` | Cria as funções e o primeiro administrador na inicialização |
| `OpcoesAdministradorInicial.cs` | Formato da seção de configuração `AdministradorInicial` |

### 5.5. Repositories

Contém as implementações concretas das interfaces de repositório definidas no Domain.

Cada implementação utiliza o `FornoDigitalDbContext` para consultar, inserir, atualizar ou excluir informações.

Exemplos:

- `ClienteRepository.cs`
- `FuncionarioRepository.cs`
- `ProdutoRepository.cs`
- `VendaRepository.cs`

Os repositórios de consulta (`ClienteConsultaRepository`, `ProdutoConsultaRepository`, `FuncionarioConsultaRepository`, `EntregaConsultaRepository`, `FidelidadeConsultaRepository`, `OfertaConsultaRepository` e `CupomConsultaRepository`) executam busca, filtro, ordenação e paginação diretamente no banco.

`Data/Transacoes/UnidadeDeTrabalho.cs` implementa `IUnidadeDeTrabalho` com uma transação do EF Core. No SQLite, a transação começa com `BEGIN IMMEDIATE`, o que impede outra gravação simultânea enquanto ela estiver aberta.

Controle de concorrência:

- `MovimentacaoPontosRepository`: o saldo muda por um único `UPDATE` condicional (`Saldo_Pontos + pontos >= 0`), junto com a gravação da movimentação.
- `CupomRepository.ReservarUtilizacaoAsync`: incrementa o contador somente enquanto o limite total não foi atingido.
- `OfertaRepository.ReservarQuantidadeAsync`: soma a quantidade vendida somente se a oferta não estiver cancelada e o limite não for ultrapassado.

A Application conhece as interfaces; a Infrastructure conhece o EF Core e implementa os contratos.

### 5.6. Migrations

Contém o histórico de evolução do banco de dados.

As migrations são geradas pelo Entity Framework Core a partir das alterações no modelo e nas configurações.

Migrations existentes no repositório:

- `InitialCreate`: criação inicial da estrutura.
- `AdicionarCatalogoProdutos`: inclusão da estrutura de produtos.
- `AdicionarVendasEConverterPrecosEmCentavos`: inclusão da estrutura de vendas e conversão dos valores monetários.
- `AdicionarCodigosBarrasProduto`: inclusão dos códigos de barras dos produtos.
- `AdicionarIndicesListagens`: índices das listagens paginadas.
- `AdicionarFormaPagamentoVenda`: inclusão da forma de pagamento nas vendas.
- `AdicionarIndiceDataCriacaoVenda`: índice da data das vendas, usado nos indicadores.
- `AdicionarFavoritoProdutos`: coluna `Favorito` na tabela `Produtos` (falsa para os produtos existentes) e índice `IX_Produtos_Favorito_Nome`.
- `AdicionarFuncionariosEAutenticacao`: tabela de funcionários, tabelas do ASP.NET Core Identity e colunas de autoria.

O arquivo `FornoDigitalDbContextModelSnapshot.cs` representa o estado atual do modelo utilizado pelo EF Core para comparar futuras alterações.

As migrations devem ser versionadas junto com o código.

---

# 6. FornoDigitalApi - API REST

Diretório:

`src/FornoDigitalApi/`

A API é a camada de apresentação do backend.

É responsável por disponibilizar os recursos do sistema por meio de endpoints HTTP.

Utiliza ASP.NET Core 10 e organiza os endpoints em Controllers.

## Estrutura

```text
FornoDigitalApi/
│
├── Autenticacao/
│   ├── PoliticasAcesso.cs
│   └── UsuarioAtualHttp.cs
│
├── Configuracoes/
│   └── AutenticacaoConfiguracao.cs
│
├── Contracts/
│   ├── Autenticacao/
│   ├── Clientes/
│   ├── Comum/
│   ├── Funcionarios/
│   ├── Indicadores/
│   ├── Produtos/
│   └── Vendas/
│
├── Controllers/
│   ├── Autenticacao/
│   ├── Clientes/
│   ├── Funcionarios/
│   ├── Indicadores/
│   ├── Produtos/
│   └── Vendas/
│
├── Properties/
│
├── Program.cs
└── FornoDigitalApi.csproj
```

### 6.1. Contracts

Contém os objetos utilizados para receber e retornar dados pela API.

São divididos entre Requests e Responses.

#### Clientes

- `CriarClienteRequest.cs`
- `EditarClienteRequest.cs`
- `ClienteResponse.cs`

#### Produtos

- `CriarProdutoRequest.cs`
- `EditarProdutoRequest.cs`
- `AlterarDisponibilidadeProdutoRequest.cs`
- `AlterarFavoritoProdutoRequest.cs`
- `ProdutoDadosRequest.cs`
- `ProdutoResponse.cs`

#### Autenticação

- `LoginRequest.cs`
- `AlterarSenhaRequest.cs`
- `SessaoUsuarioResponse.cs`

#### Funcionários

- `FuncionarioDadosRequest.cs`
- `CadastrarFuncionarioRequest.cs`
- `EditarFuncionarioRequest.cs`
- `ContaAcessoRequest.cs`
- `AlterarStatusFuncionarioRequest.cs`
- `DefinirFuncoesRequest.cs`
- `RedefinirSenhaRequest.cs`
- `FuncionarioResponse.cs`

Nenhuma resposta da API contém senha, hash de senha, carimbo de segurança ou token.

#### Vendas

- `RegistrarVendaRequest.cs`
- `RegistrarVendaItemRequest.cs`
- `CalcularVendaRequest.cs`
- `VendaResponse.cs`
- `ItemVendaResponse.cs`

#### Entregas, fidelidade, ofertas e cupons

- `Entregas/EntregaRequests.cs`: dados da entrega na venda, mudança de status, atribuição de entregador e cadastro de entregador.
- `Fidelidade/AjustarPontosRequest.cs`: ajuste manual e regras do programa.
- `Ofertas/OfertaRequest.cs` e `Cupons/CupomRequest.cs`.

As consultas desses módulos devolvem os registros de leitura da Application (`EntregaDetalhe`, `OfertaDetalhe`, `CupomDetalhe` etc.), que são DTOs próprios e não expõem entidades do domínio.

Os Contracts separam os dados expostos pela API das entidades utilizadas internamente pelo domínio.

Isso evita que os controllers precisem expor diretamente as entidades de negócio.

### 6.2. Controllers

Responsáveis por receber as requisições HTTP e encaminhar os dados para os Handlers correspondentes.

#### ClientesController.cs

Disponibiliza os endpoints relacionados ao cadastro e gerenciamento de clientes.

#### ProdutosController.cs

Disponibiliza os endpoints relacionados ao catálogo e gerenciamento de produtos.

#### VendasController.cs

Disponibiliza os endpoints relacionados ao registro e consulta de vendas.

#### IndicadoresController.cs

Disponibiliza os indicadores de vendas por período.

#### AuthController.cs

Disponibiliza login, logout, consulta da sessão atual e troca da própria senha.

#### FuncionariosController.cs

Disponibiliza os endpoints de funcionários e de suas contas de acesso.

#### EntregasController.cs, EntregadoresController.cs, FidelidadeController.cs, OfertasController.cs e CuponsController.cs

Disponibilizam os endpoints descritos na seção 9. Herdam de `Controllers/Comum/ControladorNegocioBase.cs`, que converte as exceções dos casos de uso em respostas 400, 404 ou 409.

Os controllers devem permanecer enxutos, concentrando-se na comunicação HTTP e delegando a execução dos casos de uso à Application.

### 6.3. Program.cs

É o ponto de entrada e composição da aplicação.

Responsável por configurar:

- Entity Framework Core.
- Conexão com SQLite e o interceptador de auditoria.
- Autenticação, autorização e limite de tentativas de login (por meio de `AdicionarAutenticacaoEAutorizacao()`).
- Controllers.
- Swagger e OpenAPI.
- Injeção de dependência dos repositórios.
- Injeção de dependência dos Handlers.
- Política CORS para comunicação com o frontend.
- Middlewares HTTP, na ordem: CORS, limite de requisições, autenticação e autorização.
- Criação das funções e do administrador inicial.
- Inicialização da aplicação.

Os repositórios e Handlers são registrados utilizando o ciclo de vida `Scoped`.

### 6.4. Swagger / OpenAPI

O Swagger é utilizado para documentar e testar os endpoints da API durante o desenvolvimento.

A documentação é gerada com base nos controllers, contratos e comentários XML.

No ambiente Development, a interface Swagger UI é disponibilizada pelo ASP.NET Core.

Como o Swagger está na mesma origem da API, basta chamar `POST /api/auth/login`: o cookie de sessão é gravado e as demais requisições passam a usá-lo.

---

# 7. Fluxo de execução de uma requisição

Exemplo: cadastro de um cliente.

```text
Frontend React
      |
      | POST /api/clientes
      v
FornoDigitalApi
      |
      v
ClientesController
      |
      | CriarClienteCommand
      v
FornoDigitalApplication
      |
      v
CadastrarClienteHandler
      |
      | IClienteRepository
      v
FornoDigitalInfrastructure
      |
      v
ClienteRepository
      |
      v
FornoDigitalDbContext
      |
      v
SQLite
```

O fluxo mantém cada camada responsável por sua própria função:

- API recebe e responde às requisições.
- Application executa o caso de uso.
- Domain mantém as regras de negócio.
- Infrastructure realiza a persistência.

---

# 8. Autenticação e controle de acesso

A API usa **ASP.NET Core Identity** com sessão em cookie (`FornoDigital.Sessao`: HttpOnly, SameSite=Strict, Secure, 10 h com renovação).

As tabelas do Identity ficam no mesmo banco SQLite. Senhas são gravadas somente como hash pelo Identity.

## Funções e permissões

Funções: Administrador, Gerente, Caixa e Estoquista. Uma conta pode ter mais de uma função.

A matriz de permissões fica em `src/FornoDigitalApi/Autenticacao/PoliticasAcesso.cs` e é aplicada com `[Authorize(Policy = ...)]` em cada endpoint. A mesma matriz calcula as permissões enviadas ao frontend.

| Política | Administrador | Gerente | Caixa | Estoquista |
|---|:-:|:-:|:-:|:-:|
| GerenciarFuncionarios | ✓ | | | |
| ConsultarFuncionarios | ✓ | ✓ | | |
| VisualizarIndicadores | ✓ | ✓ | | |
| OperarVendas | ✓ | ✓ | ✓ | |
| ConsultarClientes | ✓ | ✓ | ✓ | |
| EditarClientes | ✓ | ✓ | ✓ | |
| ExcluirClientes | ✓ | ✓ | | |
| ConsultarProdutos | ✓ | ✓ | ✓ | ✓ |
| EditarProdutos | ✓ | ✓ | | ✓ |
| AlterarDisponibilidadeProdutos | ✓ | ✓ | | |
| ConsultarEntregas | ✓ | ✓ | ✓ | |
| AtualizarEntregas | ✓ | ✓ | ✓ | |
| GerenciarEntregadores | ✓ | ✓ | | |
| ConsultarFidelidade | ✓ | ✓ | ✓ | |
| AjustarPontos | ✓ | ✓ | | |
| ConsultarOfertas | ✓ | ✓ | ✓ | ✓ |
| GerenciarOfertas | ✓ | ✓ | | |
| GerenciarCupons | ✓ | ✓ | | |

O uso de cupom e o resgate de pontos dentro da venda fazem parte de `OperarVendas`; o Caixa não cria cupons nem altera pontos manualmente. O Estoquista não registra vendas nem acessa entregas.

Endpoints sem política explícita exigem sessão (política padrão). Somente `POST /api/auth/login` e `POST /api/auth/logout` são públicos.

O frontend esconde telas e ações conforme as permissões, mas a autorização definitiva é sempre feita pela API.

## Regras de segurança

- Política de senha: mínimo de 8 caracteres, com maiúscula, minúscula e número.
- Bloqueio de 15 minutos após 5 tentativas inválidas e limite de 10 logins por minuto por IP.
- A mensagem de falha do login é a mesma para usuário inexistente, senha incorreta e conta bloqueada.
- Funcionários inativos não entram; ao desativar, a sessão aberta é encerrada em até 1 minuto.
- Contas novas e senhas redefinidas exigem troca no próximo acesso.
- Não é possível desativar a si mesmo, remover a própria função de Administrador nem deixar o sistema sem administrador ativo.
- Não existe cadastro público: contas são criadas somente por administradores.
- Funcionários não são excluídos, para preservar o histórico.

## Auditoria

`Clientes`, `Produtos`, `Vendas`, `Entregas`, `Entregadores`, `Ofertas`, `Cupons`, `Movimentacoes_Pontos` e `Utilizacoes_Cupom` guardam `Criado_Por_Funcionario_Id` (e `Atualizado_Por_Funcionario_Id` nas tabelas que podem ser alteradas), preenchidos automaticamente pelo `AuditoriaInterceptor`. No extrato de pontos, o ajuste manual mostra o funcionário que o registrou.

## Primeiro administrador

Criado na inicialização, somente se não houver administrador ativo, a partir da seção `AdministradorInicial` (User Secrets em desenvolvimento; variáveis de ambiente em produção). Nunca grave essa senha em arquivos versionados.

```powershell
dotnet user-secrets set "AdministradorInicial:Nome" "Nome" --project .\src\FornoDigitalApi\FornoDigitalApi.csproj
dotnet user-secrets set "AdministradorInicial:Login" "login" --project .\src\FornoDigitalApi\FornoDigitalApi.csproj
dotnet user-secrets set "AdministradorInicial:Senha" "SenhaForte123" --project .\src\FornoDigitalApi\FornoDigitalApi.csproj
```

No primeiro acesso, a troca da senha é obrigatória. Depois, remova a senha do cofre:

```powershell
dotnet user-secrets remove "AdministradorInicial:Senha" --project .\src\FornoDigitalApi\FornoDigitalApi.csproj
```

Em produção, use as variáveis de ambiente `AdministradorInicial__Nome`, `AdministradorInicial__Login` e `AdministradorInicial__Senha`.

## Endpoints

| Método | Rota | Acesso |
|---|---|---|
| POST | `/api/auth/login` | público |
| POST | `/api/auth/logout` | público |
| GET | `/api/auth/me` | autenticado |
| POST | `/api/auth/alterar-senha` | autenticado |
| GET | `/api/funcionarios` | Administrador, Gerente |
| GET | `/api/funcionarios/{id}` | Administrador, Gerente |
| POST | `/api/funcionarios/cadastrar` | Administrador |
| PUT | `/api/funcionarios/{id}/editar` | Administrador |
| PATCH | `/api/funcionarios/{id}/status` | Administrador |
| POST | `/api/funcionarios/{id}/conta` | Administrador |
| PUT | `/api/funcionarios/{id}/funcoes` | Administrador |
| POST | `/api/funcionarios/{id}/redefinir-senha` | Administrador |
| GET | `/api/produtos/favoritos` | ConsultarProdutos |
| PATCH | `/api/produtos/{id}/favorito` | EditarProdutos |

A listagem paginada de produtos (`GET /api/produtos`) também aceita `filtro=favoritos`.

## Frontend

O cookie exige que frontend e API estejam na mesma origem. Em desenvolvimento, o Vite repassa `/api` para a API (proxy); em produção, publique os dois no mesmo domínio.

---

# 9. Entregas, fidelidade, ofertas do dia e cupons

## Registro da venda

O frontend envia somente o que o caixa escolhe: cliente, produtos e quantidades, forma de pagamento, desconto manual, código do cupom, pontos a usar, dados da entrega e uma chave de idempotência. Preços, ofertas, desconto do cupom, saldo de pontos e limites são sempre lidos e recalculados no backend.

Ordem do cálculo (`ServicoPrecificacaoVenda`):

1. **Ofertas do dia**: o item recebe o preço promocional da oferta ativa do produto. Se o pedido passar da quantidade restante (ou do limite por cliente), o excedente sai em uma segunda linha com o preço normal.
2. **Cupom**: aplicado sobre o subtotal já com as ofertas. Um cupom por venda.
3. **Desconto manual**: limitado ao valor que sobra depois do cupom.
4. **Pontos**: aplicados sobre o valor que sobra depois do cupom e do desconto manual.
5. **Pontos ganhos**: calculados sobre o total efetivamente pago.

`POST /api/vendas/calcular` devolve esse cálculo sem gravar nada. Cupom ou resgate inválidos voltam com o motivo (`mensagemCupom`, `mensagemPontos`) e estoque insuficiente volta como aviso.

`POST /api/vendas/registrar` executa, em uma única transação: cálculo (agora exigindo cupom, pontos e estoque válidos), gravação da venda e dos itens, baixa do estoque, reserva da quantidade das ofertas, reserva e registro do uso do cupom, resgate e acúmulo de pontos e criação da entrega. Se qualquer etapa falhar, nada é gravado.

Se a mesma requisição for repetida com a mesma `chaveIdempotencia` (por exemplo, após falha de rede), a API devolve a venda já registrada (200) em vez de criar outra.

## Entregas

- Criadas junto com a venda, quando o caixa marca "Venda para entrega". Uma venda tem no máximo uma entrega.
- O endereço e o telefone são copiados para a entrega; o cadastro do cliente não muda.
- O bairro é normalizado (sem acentos, maiúsculas e espaços repetidos) para agrupar "Centro", "centro" e "Céntro" juntos.
- Status: Pendente → Em andamento (exige entregador) → Concluída. Pendente ou Em andamento podem ser canceladas com motivo. A venda continua registrada.
- Entregadores não têm login. Somente entregadores ativos recebem entregas.

## Programa de fidelidade

Regra em vigor (`PoliticaFidelidade.Padrao`):

- Todos os clientes cadastrados participam; vendas sem cliente não acumulam pontos.
- 1 ponto por R$ 1,00 pago, arredondado para baixo (R$ 25,99 gera 25 pontos).
- Resgate a partir de 100 pontos; cada ponto vale R$ 0,05 (100 pontos = R$ 5,00).
- O resgate cobre no máximo 50% do valor da compra (após cupom e desconto manual).
- O saldo nunca fica negativo: a verificação é feita no banco, junto com a gravação.
- Ajustes manuais exigem justificativa e ficam no extrato com o funcionário que os registrou.

## Ofertas do dia

- Uma oferta por produto em cada período (sem sobreposição).
- O preço promocional precisa ser menor que o preço atual do produto. Se o preço do produto baixar e ficar igual ou menor que o promocional, a oferta deixa de ser aplicada.
- Limite total e limite por cliente são opcionais. Ofertas com limite por cliente só são aplicadas quando a venda tem cliente identificado.
- Depois da primeira venda, o preço promocional e o início não podem mudar; a quantidade limite não pode ficar abaixo da já vendida.

## Cupons de desconto

- Código único sem diferenciar maiúsculas e minúsculas (gravado em maiúsculas): letras sem acento, números, hífen e sublinhado.
- Valor fixo ou percentual (com desconto máximo opcional), compra mínima opcional e validade.
- Limite total e limite por cliente opcionais. O limite por cliente exige cliente identificado na venda.
- Depois do primeiro uso, tipo, valor e desconto máximo não podem mudar. Cupons são desativados, nunca excluídos.

## Endpoints

| Método | Rota | Acesso |
|---|---|---|
| POST | `/api/vendas/calcular` | OperarVendas |
| POST | `/api/vendas/registrar` | OperarVendas |
| GET | `/api/entregas` | ConsultarEntregas |
| GET | `/api/entregas/resumo` | ConsultarEntregas |
| GET | `/api/entregas/por-venda/{vendaId}` | ConsultarEntregas |
| PATCH | `/api/entregas/{id}/status` | AtualizarEntregas |
| PATCH | `/api/entregas/{id}/entregador` | AtualizarEntregas |
| GET | `/api/entregadores` | ConsultarEntregas |
| POST | `/api/entregadores` | GerenciarEntregadores |
| PUT | `/api/entregadores/{id}` | GerenciarEntregadores |
| PATCH | `/api/entregadores/{id}/status` | GerenciarEntregadores |
| GET | `/api/fidelidade/regras` | ConsultarFidelidade |
| GET | `/api/fidelidade/clientes` | ConsultarFidelidade |
| GET | `/api/fidelidade/clientes/{clienteId}/extrato` | ConsultarFidelidade |
| POST | `/api/fidelidade/clientes/{clienteId}/ajustes` | AjustarPontos |
| GET | `/api/ofertas` | ConsultarOfertas |
| GET | `/api/ofertas/vigentes` | ConsultarOfertas |
| POST | `/api/ofertas` | GerenciarOfertas |
| PUT | `/api/ofertas/{id}` | GerenciarOfertas |
| PATCH | `/api/ofertas/{id}/cancelar` | GerenciarOfertas |
| GET | `/api/cupons` | GerenciarCupons |
| GET | `/api/cupons/{id}/utilizacoes` | GerenciarCupons |
| POST | `/api/cupons` | GerenciarCupons |
| PUT | `/api/cupons/{id}` | GerenciarCupons |
| PATCH | `/api/cupons/{id}/status` | GerenciarCupons |

Datas são enviadas e devolvidas em UTC (ISO 8601).

## Testes

O projeto `tests/FornoDigital.Tests` (xUnit) cobre as regras do domínio (fidelidade, cupons, ofertas, entregas e descontos da venda) e o cálculo da venda com repositórios em memória.

```powershell
dotnet test .\FornoDigital.BackEnd.slnx
```

---

# 10. Banco de dados - SQLite

O FornoDigital utiliza SQLite como banco de dados relacional.

A escolha foi feita considerando uma instalação simplificada, sem necessidade de manter um servidor de banco de dados separado.

O arquivo do banco pode ser armazenado em uma máquina dedicada, permitindo que a aplicação utilize uma estrutura de infraestrutura reduzida.

O acesso é realizado pelo Entity Framework Core 10.

### Connection String

A aplicação utiliza a chave de configuração:

`FornoDigitalConnection`

Exemplo:

```json
{
  "ConnectionStrings": {
    "FornoDigitalConnection": "Data Source=C:\\Forno Digital\\BD\\fornodigital-dev.db"
  }
}
```

O diretório informado no caminho do banco precisa existir e possuir permissão de escrita.

Não versione arquivos de configuração com caminhos pessoais, credenciais ou informações específicas de uma máquina.

Configure os valores localmente por variáveis de ambiente, User Secrets ou arquivos de configuração não versionados.

---

# 11. Configuração e execução

## Pré-requisitos

- .NET 10 SDK.
- Entity Framework Core 10.
- Ferramenta `dotnet-ef` compatível com a versão do EF Core.
- Diretório de destino do SQLite criado e acessível.
- Migrations aplicadas (`dotnet ef database update`) antes da primeira execução.
- Administrador inicial configurado por User Secrets (seção 8).

### Restaurar dependências

Na raiz do repositório:

```powershell
dotnet restore .\FornoDigital.BackEnd.slnx
```

### Compilar a solução

```powershell
dotnet build .\FornoDigital.BackEnd.slnx
```

### Executar os testes

```powershell
dotnet test .\FornoDigital.BackEnd.slnx
```

### Executar a API

```powershell
dotnet run --project .\src\FornoDigitalApi\FornoDigitalApi.csproj
```

O endereço HTTPS local configurado atualmente é:

`https://localhost:7199`

Confirme as URLs efetivas no terminal ou no perfil de execução, pois elas podem variar conforme o ambiente.

### Acessar o Swagger

Com a API em execução no ambiente Development:

`https://localhost:7199/swagger`

A interface permite visualizar os endpoints, consultar contratos e executar requisições HTTP.

---

# 12. Gerenciamento de migrations

As migrations devem ser criadas a partir das alterações nas entidades e configurações do modelo.

O projeto responsável pelas migrations é `FornoDigitalInfrastructure`, enquanto o projeto de inicialização é `FornoDigitalApi`.

Os comandos devem ser executados na raiz `FornoDigital.BackEnd`.

### Criar uma migration

```powershell
dotnet ef migrations add NomeDaMigration `
  --project .\src\FornoDigitalInfrastructure\FornoDigitalInfrastructure.csproj `
  --startup-project .\src\FornoDigitalApi\FornoDigitalApi.csproj
```

### Aplicar as migrations

```powershell
dotnet ef database update `
  --project .\src\FornoDigitalInfrastructure\FornoDigitalInfrastructure.csproj `
  --startup-project .\src\FornoDigitalApi\FornoDigitalApi.csproj
```

### Remover a última migration ainda não aplicada

```powershell
dotnet ef migrations remove `
  --project .\src\FornoDigitalInfrastructure\FornoDigitalInfrastructure.csproj `
  --startup-project .\src\FornoDigitalApi\FornoDigitalApi.csproj
```

Antes de remover ou alterar migrations, verifique se elas já foram aplicadas em algum banco compartilhado ou ambiente de produção.

---

# 13. Padrões de desenvolvimento

Para manter a arquitetura organizada e facilitar a evolução do backend, devem ser observadas as seguintes convenções:

### Domain

- Manter as entidades independentes de tecnologias externas.
- Encapsular as regras de negócio nas próprias entidades.
- Evitar setters públicos desnecessários.
- Utilizar métodos de domínio para alterar o estado das entidades.
- Manter os contratos de repositório separados das implementações.

### Application

- Criar um caso de uso específico para cada operação.
- Separar Commands de Queries.
- Manter os Handlers responsáveis pela coordenação dos casos de uso.
- Não acessar diretamente o DbContext.
- Utilizar interfaces para acessar a persistência.

### Infrastructure

- Implementar os contratos definidos no Domain.
- Manter as configurações do EF Core separadas das entidades.
- Utilizar migrations para evoluir o banco.
- Preservar a precisão dos valores monetários.
- Utilizar operações assíncronas para acesso aos dados.

### API

- Manter controllers enxutos.
- Utilizar Requests e Responses próprios.
- Não expor diretamente as entidades do Domain.
- Encaminhar operações para os Handlers da Application.
- Documentar endpoints e contratos.
- Proteger cada endpoint com a política adequada (`[Authorize(Policy = ...)]`).

---

# 14. Evolução do projeto

Ao desenvolver uma nova funcionalidade, seguir o fluxo:

1. Identificar e implementar as regras necessárias no Domain.
2. Criar os Commands, Queries e Handlers na Application.
3. Definir ou atualizar os contratos de repositório.
4. Implementar os repositórios na Infrastructure.
5. Configurar os mapeamentos do Entity Framework Core.
6. Criar e revisar uma migration quando houver alteração no banco.
7. Cobrir as regras novas com testes em `tests/FornoDigital.Tests`.
8. Criar os Contracts HTTP.
9. Expor os endpoints por meio dos Controllers.
10. Definir a política de acesso de cada endpoint em `PoliticasAcesso.cs`.
11. Registrar as dependências no `Program.cs`.
12. Testar a operação pelo Swagger e pela aplicação frontend, com cada função de acesso.

A implementação deve respeitar a direção das dependências da Clean Architecture.

---

**FornoDigital Backend**  
API REST desenvolvida com ASP.NET Core 10, C#, Entity Framework Core e SQLite.