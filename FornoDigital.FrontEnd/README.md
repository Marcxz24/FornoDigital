# FornoDigital - Frontend

Interface web do **FornoDigital**, sistema de gestão desenvolvido para padarias, mercearias e pequenos estabelecimentos comerciais.

O frontend é responsável pela experiência visual e pela interação com o usuário, permitindo administrar clientes, produtos e vendas por meio de uma aplicação desenvolvida com React e TypeScript.

---

## 1. Tecnologias utilizadas

| Tecnologia | Finalidade |
|---|---|
| React 19 | Construção da interface por componentes |
| TypeScript 6 | Tipagem estática e segurança durante o desenvolvimento |
| Vite 8 | Servidor de desenvolvimento e build |
| SweetAlert2 11 | Notificações, alertas e confirmações |
| Recharts 3 | Gráficos da tela de indicadores |
| CSS3 | Estilização e responsividade |
| ESLint | Análise estática e padronização do código |

### React

O React é utilizado para construir a interface por meio de componentes reutilizáveis.

Cada funcionalidade possui componentes próprios, permitindo separar a apresentação, o comportamento e os dados de cada módulo.

A aplicação utiliza componentes funcionais e Hooks do React para controlar estados, efeitos e ciclo de vida dos componentes.

### TypeScript

O TypeScript adiciona tipagem estática ao JavaScript.

No FornoDigital, é utilizado para definir os contratos de dados, propriedades dos componentes, parâmetros das funções e respostas recebidas da API.

Exemplos de arquivos que utilizam essa organização:

- `cliente.ts`
- `produto.ts`
- `venda.ts`

Essa abordagem reduz erros de tipagem e facilita a manutenção e evolução do sistema.

### Vite

O Vite é responsável pelo ambiente de desenvolvimento e pelo processo de compilação da aplicação.

Entre seus recursos estão:

- Inicialização rápida do servidor local.
- Hot Module Replacement (HMR).
- Build otimizado para produção.
- Integração com React e TypeScript.

### SweetAlert2

O SweetAlert2 é utilizado para apresentar notificações e diálogos de confirmação.

Sua implementação foi centralizada em:

`src/shared/utils/notificacoes.ts`

Foram criadas duas funções principais:

- `notificar(icon, titulo)`: apresenta uma notificação temporária no canto superior direito.
- `confirmarAcao(titulo, texto)`: apresenta um diálogo de confirmação e retorna `Promise<boolean>`.

A função de confirmação não executa diretamente a operação. Ela apenas informa se o usuário confirmou ou cancelou, deixando a ação sob responsabilidade do componente ou fluxo que a chamou.

As notificações utilizam as cores do tema visual da aplicação, permitindo integração com os modos claro e escuro.

---

## 2. Estrutura de diretórios

```text
FornoDigital.FrontEnd/
│
├── public/
├── src/
│   ├── App/
│   ├── assets/
│   ├── features/
│   │   ├── autenticacao/
│   │   ├── clientes/
│   │   ├── cupons/
│   │   ├── dashboard/
│   │   ├── entregas/
│   │   ├── fidelidade/
│   │   ├── funcionarios/
│   │   ├── indicadores/
│   │   ├── ofertas/
│   │   ├── produtos/
│   │   └── vendas/
│   │
│   ├── infrastructure/
│   │   └── api/
│   │
│   ├── shared/
│   │   ├── components/
│   │   ├── styles/
│   │   └── utils/
│   │
│   ├── styles/
│   ├── App.css
│   ├── index.css
│   ├── main.tsx
│   └── vite-env.d.ts
│
├── index.html
├── package.json
├── package-lock.json
├── tsconfig.json
├── tsconfig.app.json
├── tsconfig.node.json
└── vite.config.ts
```

A aplicação utiliza uma organização orientada a funcionalidades (*Feature-Based Architecture*).

Isso significa que os arquivos relacionados a uma funcionalidade ficam agrupados dentro de sua própria pasta, evitando que todos os componentes, páginas e estilos fiquem concentrados em diretórios genéricos.

---

## 3. Organização da pasta src

### 3.1. App

Diretório:

`src/App/`

Contém o componente principal da aplicação.

Responsabilidades:

- Inicializar a estrutura principal da interface.
- Exibir a verificação de sessão, o login ou a troca obrigatória de senha antes do sistema.
- Controlar a navegação entre as páginas, abrindo somente as telas permitidas para a sessão.
- Organizar o layout geral.
- Gerenciar o tema visual da aplicação.

A navegação atual é controlada pelo estado da aplicação e pela seleção de páginas na barra lateral.
Após o login, cada função começa na primeira tela que pode acessar (por exemplo, Caixa em Registrar Venda e Estoquista em Listar Produtos).

O tema claro/escuro é armazenado no `localStorage`, utilizando a chave `fornodigital-theme`.

### 3.2. Features

Diretório:

`src/features/`

É o principal agrupamento funcional do frontend.

Cada módulo possui seus próprios componentes, páginas, Hooks, tipos e estilos.

#### Autenticação

`src/features/autenticacao/`

```text
autenticacao/
├── components/
│   ├── CampoSenha.tsx          # campo de senha com Mostrar/Ocultar
│   └── RequisitosSenha.tsx     # regras da política de senha
├── context/
│   ├── AuthProvider.tsx        # mantém a sessão em memória
│   └── contextoAutenticacao.ts
├── hooks/
│   └── useAutenticacao.ts
├── pages/
│   ├── LoginPage.tsx
│   └── AlterarSenhaPage.tsx    # troca obrigatória (primeiro acesso) e voluntária
├── styles/
│   └── autenticacao.css
├── types/
│   └── autenticacao.ts         # funções, permissões e sessão
└── utils/
    ├── permissoes.ts           # permissão necessária para cada tela
    └── politicaSenha.ts        # política de senha e gerador de senha temporária
```

Responsabilidades:

- Login, logout e troca da própria senha.
- Restaurar a sessão ao recarregar a página (`GET /api/auth/me`).
- Voltar para o login quando a API responde 401 (sessão expirada, funcionário desativado ou senha redefinida).
- Informar as permissões da sessão (`possuiPermissao`) para esconder telas e ações não permitidas.

As permissões exibidas são calculadas pela API a partir das funções da conta. Esconder um botão é apenas conveniência: **a API valida a permissão em todas as requisições**.

#### Funcionários

`src/features/funcionarios/`

```text
funcionarios/
├── components/
│   ├── AcessoFuncionarioPanel.tsx  # conta, funções e redefinição de senha
│   ├── CampoFuncoes.tsx
│   ├── CamposContaAcesso.tsx
│   ├── FuncionarioForm.tsx
│   └── ListaFuncionarios.tsx
├── hooks/
│   └── useFuncionariosData.ts
├── pages/
│   └── FuncionariosPage.tsx
├── styles/
│   └── funcionarios.css
├── types/
│   └── funcionario.ts
└── utils/
    ├── contaAcesso.ts
    ├── cpf.ts
    └── funcoes.ts
```

Responsabilidades:

- Listagem paginada com busca, filtro (ativos, inativos, todos) e ordenação.
- Cadastro e edição dos dados do funcionário, com criação opcional da conta de acesso.
- Ativação e desativação (funcionários não são excluídos).
- Criação de conta, alteração de funções e redefinição de senha temporária.
- Administradores gerenciam; Gerentes apenas consultam.

#### Clientes

`src/features/clientes/`

Responsável pela gestão de clientes.

Estrutura:

```text
clientes/
├── components/
│   ├── ClienteForm.tsx
│   ├── ConfirmarExclusaoCliente.tsx
│   └── ListaClientes.tsx
│
├── hooks/
│   └── useClientesData.ts
│
├── pages/
│   └── ClientesPage.tsx
│
├── styles/
│   └── clientes.css
│
└── types/
    └── cliente.ts
```

Responsabilidades:

- Cadastro de clientes.
- Edição de informações cadastrais.
- Listagem de clientes.
- Confirmação de exclusão.
- Gerenciamento dos dados recebidos da API.

#### Dashboard

`src/features/dashboard/`

Responsável pela página inicial do sistema.

Estrutura:

```text
dashboard/
├── components/
│   ├── ClientList.tsx
│   ├── FavoriteProducts.tsx
│   ├── ProductList.tsx
│   ├── Sidebar.tsx
│   └── SummaryCards.tsx
│
├── hooks/
│   └── useDashboardData.ts
│
├── pages/
│   └── DashboardPage.tsx
│
├── styles/
│   ├── dashboard.css
│   └── sidebar.css
│
└── utils/
    └── estoqueProduto.ts
```

Responsabilidades:

- Apresentar o painel principal.
- Exibir informações resumidas.
- Exibir os gráficos de vendas dos últimos 30 dias (componente `IndicadoresDashboard`, da feature de indicadores).
- Exibir os produtos favoritos ao lado dos mais vendidos (`FavoriteProducts`). Quem pode editar produtos também consegue desmarcar o favorito por ali.
- Organizar a navegação lateral.
- Apresentar informações de clientes e produtos.

#### Indicadores

`src/features/indicadores/`

Responsável pela tela de análise de vendas com gráficos e indicadores.

Estrutura:

```text
indicadores/
├── components/
│   ├── estiloGraficos.ts
│   ├── FiltroPeriodo.tsx
│   ├── GraficoFormasPagamento.tsx
│   ├── GraficoFormasPagamentoBarras.tsx
│   ├── GraficoVendasDiarias.tsx
│   ├── IndicadoresDashboard.tsx
│   ├── RankingProdutos.tsx
│   └── ResumoIndicadores.tsx
│
├── hooks/
│   └── useIndicadoresVendas.ts
│
├── pages/
│   └── IndicadoresPage.tsx
│
├── styles/
│   └── indicadores.css
│
├── types/
│   └── indicadores.ts
│
└── utils/
    ├── coresGraficos.ts
    └── periodo.ts
```

Responsabilidades:

- Filtrar os indicadores por período (atalhos ou datas).
- Apresentar o resumo do período: quantidade de vendas, faturamento, ticket médio e produto mais vendido.
- Exibir o ranking dos produtos mais vendidos por faturamento.
- Exibir o gráfico de pizza do faturamento por forma de pagamento.
- Exibir o gráfico de linhas do faturamento diário dos produtos mais vendidos.

Os valores são calculados pela API; o frontend apenas apresenta os resultados.

A página é carregada sob demanda (`React.lazy`), para que a biblioteca de gráficos só seja baixada quando a tela for aberta.

O componente `IndicadoresDashboard` exibe na Visão geral, abaixo dos cards de resumo, os gráficos de barras dos produtos mais vendidos e do faturamento por forma de pagamento dos últimos 30 dias. Ele também é carregado sob demanda pelo `DashboardPage`, que passa o painel de favoritos pela propriedade `painelAoLadoDoRanking`. Assim os favoritos ficam ao lado dos mais vendidos e continuam visíveis mesmo sem vendas no período ou quando os gráficos falham.

#### Produtos

`src/features/produtos/`

Responsável pelo gerenciamento do catálogo de produtos.

Estrutura:

```text
produtos/
├── components/
│   ├── ProdutoCatalog.tsx
│   ├── ProdutoFilters.tsx
│   └── ProdutoForm.tsx
│
├── hooks/
│   └── useProdutosData.ts
│
├── pages/
│   ├── CadastrarProdutoPage.tsx
│   └── ListarProdutosPage.tsx
│
├── styles/
│   └── produtos.css
│
└── types/
    └── produto.ts
```

Responsabilidades:

- Cadastro de produtos.
- Edição de produtos.
- Listagem do catálogo.
- Filtros de produtos, incluindo o filtro "Favoritos".
- Marcação de favoritos pela estrela ao lado do nome, disponível para quem pode editar produtos.
- Gerenciamento dos dados e integração com a API.

#### Vendas

`src/features/vendas/`

Responsável pela operação de vendas e pela interface de PDV (Ponto de Venda).

Estrutura:

```text
vendas/
├── components/
│   ├── NewSaleForm.tsx
│   ├── ProductSearch.tsx
│   ├── SaleCart.tsx
│   ├── SaleDelivery.tsx
│   ├── SaleDetails.tsx
│   ├── SaleSummary.tsx
│   └── SalesList.tsx
│
├── hooks/
│   ├── usePrecificacaoVenda.ts
│   └── useVendasData.ts
│
├── pages/
│   └── VendasPage.tsx
│
├── styles/
│   ├── pos.css
│   └── sales.css
│
├── types/
│   └── venda.ts
│
└── utils/
    └── entregaFormulario.ts
```

Responsabilidades:

- Pesquisa de produtos.
- Montagem do carrinho.
- Organização dos itens da venda.
- Apresentação de valores e resumo da operação.
- Registro de vendas.
- Consulta e visualização das vendas realizadas.
- Cupom de desconto, uso de pontos de fidelidade e dados da entrega no caixa.

Os valores do caixa (preço de cada item, ofertas do dia, cupom, desconto manual, pontos e total) são calculados pela API em `POST /api/vendas/calcular`. O hook `usePrecificacaoVenda` pede o cálculo a cada alteração do carrinho ou dos descontos (com uma pequena pausa) e a tela apenas exibe o resultado: o frontend não calcula preços nem descontos. No registro, a API recalcula tudo.

Cada tentativa de venda envia uma `chaveIdempotencia` (gerada com `crypto.randomUUID()`). Se o envio for repetido após uma falha de rede, a API devolve a mesma venda em vez de duplicá-la. A chave muda somente depois de uma venda registrada com sucesso.

A busca de produtos destaca os produtos com oferta ativa (`GET /api/ofertas/vigentes`). O detalhe da venda mostra a origem de cada desconto, os pontos e a entrega, quando houver.

#### Entregas

`src/features/entregas/`

- `pages/EntregasPage.tsx`: listagem paginada com busca, filtros (status, bairro, entregador e período), atribuição de entregador, início, conclusão e cancelamento (com motivo), e o resumo por bairro e por entregador.
- `pages/EntregadoresPage.tsx`: cadastro, edição, ativação e desativação de entregadores (sem acesso ao sistema).
- `components/ListaEntregas.tsx` e `components/ResumoEntregasPainel.tsx`.
- `types/entrega.ts`: tipos, nomes dos status e `codigoCurtoVenda` (identificação curta da venda: os 8 primeiros caracteres do identificador).

#### Fidelidade

`src/features/fidelidade/`

- `pages/FidelidadePage.tsx`: regras em vigor e clientes com saldo de pontos.
- `components/ExtratoFidelidadePainel.tsx`: extrato do cliente e, para Administrador e Gerente, o ajuste manual com justificativa.

#### Ofertas do dia e cupons

`src/features/ofertas/` e `src/features/cupons/`

- `OfertasPage.tsx` e `OfertaForm.tsx`: listagem por situação, cadastro, edição e cancelamento de ofertas. O Caixa e o Estoquista apenas consultam.
- `CuponsPage.tsx`, `CupomForm.tsx` e `UtilizacoesCupomPainel.tsx`: listagem por situação, cadastro, edição, ativação/desativação e histórico de uso. Somente Administrador e Gerente.

---

### 3.3. Infrastructure

Diretório:

`src/infrastructure/api/`

Responsável pela comunicação entre o frontend e o backend.

Estrutura:

```text
api/
├── httpClient.ts
├── authApi.ts
├── clientesApi.ts
├── funcionariosApi.ts
├── indicadoresApi.ts
├── cuponsApi.ts
├── entregasApi.ts
├── fidelidadeApi.ts
├── ofertasApi.ts
├── produtosApi.ts
└── vendasApi.ts
```

#### httpClient.ts

Centraliza as requisições HTTP realizadas pela aplicação.

Disponibiliza funções genéricas:

- `getJson<T>()`
- `getJsonOuNulo<T>()` (devolve `null` quando a API responde 204)
- `postJson<TRequest, TResponse>()`
- `putJson<TRequest, TResponse>()`
- `patchJson<TRequest, TResponse>()`
- `postNoContent<TRequest>()`
- `deleteRequest()`

Responsabilidades:

- Definir a URL base da API.
- Configurar os métodos HTTP.
- Serializar dados para JSON.
- Processar respostas.
- Identificar erros HTTP.
- Extrair mensagens de erro do ASP.NET Core, incluindo respostas no formato `ProblemDetails` e erros de validação.
- Enviar o cookie de sessão em todas as requisições (`credentials: "same-origin"`).
- Avisar a aplicação quando a API responde 401 fora das rotas de autenticação, e lançar `ErroHttp` com o status da resposta.

Por padrão, as requisições usam a mesma origem do frontend (`/api/...`). Em desenvolvimento, o proxy do Vite repassa essas chamadas para a API. A variável `VITE_API_BASE_URL` só é necessária se a API for publicada em outro caminho da mesma origem.

#### authApi.ts

Centraliza login, logout, consulta da sessão e troca de senha.

#### funcionariosApi.ts

Centraliza as chamadas HTTP relacionadas aos funcionários e às contas de acesso.

#### clientesApi.ts

Centraliza as chamadas HTTP relacionadas aos clientes.

#### indicadoresApi.ts

Centraliza as chamadas HTTP relacionadas aos indicadores de vendas.

#### produtosApi.ts

Centraliza as chamadas HTTP relacionadas aos produtos, incluindo `alterarFavoritoProduto` e `listarProdutosFavoritos`.

#### vendasApi.ts

Centraliza as chamadas HTTP relacionadas às vendas, incluindo o cálculo da prévia (`calcularVenda`).

#### entregasApi.ts, fidelidadeApi.ts, ofertasApi.ts e cuponsApi.ts

Centralizam as chamadas HTTP de entregas e entregadores, do programa de fidelidade, das ofertas do dia e dos cupons.

A separação evita que os componentes precisem conhecer diretamente os detalhes de comunicação com a API.

---

### 3.4. Shared

Diretório:

`src/shared/`

Contém recursos compartilhados entre diferentes funcionalidades.

Estrutura:

```text
shared/
├── components/
│   ├── EmptyState.tsx
│   ├── ErrorState.tsx
│   └── LoadingState.tsx
│
├── styles/
│   └── notificacoes.css
│
└── utils/
    ├── formatCurrency.ts
    ├── formatDate.ts
    ├── notificacoes.ts
    └── unidadeMedida.ts
```

#### Components

Componentes reutilizáveis para representar estados comuns da interface:

- `EmptyState`: apresentação de conteúdo vazio.
- `ErrorState`: apresentação de erros.
- `LoadingState`: apresentação de carregamento.
- `CabecalhoPagina`: cabeçalho padrão das telas de gestão.

#### Utils

Funções auxiliares reutilizáveis:

- `formatCurrency.ts`: formatação de valores monetários.
- `formatDate.ts`: formatação de datas.
- `notificacoes.ts`: notificações, confirmações e pedido de texto obrigatório (`solicitarTexto`, usado no motivo do cancelamento de entregas) com SweetAlert2.
- `dataHora.ts`: conversão entre campos de data/hora do navegador e datas UTC da API.
- `unidadeMedida.ts`: funções relacionadas às unidades de medida.

---

### 3.5. Styles

Diretório:

`src/styles/`

Contém os estilos globais e compartilhados da aplicação.

Estrutura:

```text
styles/
├── base.css
├── components.css
├── global.css
├── layout.css
├── scrollbar.css
├── states.css
└── tokens.css
```

Responsabilidades:

- Definir estilos globais.
- Centralizar variáveis e tokens visuais.
- Padronizar componentes.
- Organizar layouts.
- Definir estados visuais.
- Personalizar barras de rolagem.

O arquivo `global.css` centraliza a importação dos estilos utilizados pela aplicação.

---

## 4. Comunicação com o Backend

O frontend consome a API REST desenvolvida em ASP.NET Core 10.

O fluxo de comunicação é:

1. O usuário interage com uma página ou componente.
2. O componente utiliza o Hook ou módulo da funcionalidade.
3. O módulo chama o serviço correspondente em `infrastructure/api`.
4. O serviço utiliza `httpClient.ts`.
5. A requisição é enviada para a API.
6. O backend processa a operação e retorna uma resposta JSON.
7. O frontend atualiza a interface conforme o resultado.

Os tipos TypeScript devem permanecer alinhados aos contratos HTTP definidos pelo backend.

### Sessão e segurança

- A API mantém a sessão em um cookie `HttpOnly` e `SameSite=Strict` (`FornoDigital.Sessao`). O JavaScript não consegue ler o cookie, e **nenhum token ou senha é salvo no `localStorage`**.
- Para o cookie ser aceito, o frontend e a API precisam estar na mesma origem. Em desenvolvimento isso é feito pelo proxy do Vite (`vite.config.ts`); em produção, publique o frontend e a API no mesmo domínio (por exemplo, servindo o `dist` pela própria API ou por um proxy reverso).
- O frontend esconde telas e ações conforme as permissões da sessão, mas a autorização definitiva é sempre feita pela API.

**Importante:** regras de negócio e validações definitivas devem ser aplicadas no backend. As validações do frontend servem principalmente para melhorar a experiência do usuário.

---

## 5. Configuração do ambiente

### Pré-requisitos

- Node.js compatível com a versão do Vite utilizada.
- npm.
- Backend do FornoDigital configurado e em execução para testar a integração.

### Instalação

No terminal:

```powershell
cd FornoDigital.FrontEnd
npm install
```

### Configuração da API

O frontend chama a API pelo proxy do Vite. O endereço padrão da API é `https://localhost:7199`. Para usar outro endereço, crie um arquivo `.env.local` na raiz do frontend:

```env
VITE_API_PROXY_TARGET=https://localhost:7199
```

Não defina `VITE_API_BASE_URL` apontando para outra origem (por exemplo, `https://localhost:7199`): o cookie de sessão não seria enviado e o login não funcionaria.

Não coloque senhas, chaves privadas ou segredos em variáveis com prefixo `VITE_`, pois elas são disponibilizadas ao código executado no navegador.

### Executar em desenvolvimento

```powershell
npm run dev
```

O Vite apresentará no terminal o endereço local da aplicação, normalmente:

`http://localhost:5173`

A API precisa estar em execução. No primeiro acesso, entre com o administrador inicial configurado no backend (User Secrets); a troca da senha temporária será exigida.

### Outros comandos

| Comando | Descrição |
|---|---|
| `npm run dev` | Inicia o servidor de desenvolvimento |
| `npm run build` | Executa a verificação TypeScript e gera o build |
| `npm run lint` | Executa o ESLint |
| `npm run preview` | Executa uma pré-visualização do build |

---

## 6. Padrões de desenvolvimento

Para manter o projeto organizado e facilitar sua evolução, devem ser observadas as seguintes convenções:

- Organizar o código por funcionalidade dentro de `features`.
- Manter componentes pequenos e com responsabilidades bem definidas.
- Utilizar TypeScript para tipagem de dados e propriedades.
- Utilizar Hooks para encapsular lógica reutilizável de estado e operações.
- Centralizar requisições HTTP em `infrastructure/api`.
- Centralizar notificações em `shared/utils/notificacoes.ts`.
- Manter funções genéricas e componentes reutilizáveis em `shared`.
- Evitar duplicação de código.
- Não implementar regras de negócio definitivas exclusivamente no frontend.
- Não acessar a API diretamente de componentes quando existir um serviço específico para a funcionalidade.

---

## 7. Evolução do projeto

Ao desenvolver uma nova funcionalidade:

1. Criar sua pasta dentro de `features`.
2. Organizar componentes, páginas, Hooks, tipos e estilos conforme a necessidade.
3. Criar ou atualizar o módulo de comunicação HTTP em `infrastructure/api`.
4. Utilizar componentes e funções compartilhadas quando aplicável.
5. Manter os contratos TypeScript compatíveis com a API.
6. Executar o lint e o build para verificar a aplicação.

---

**FornoDigital Frontend**  
Interface de gestão desenvolvida com React e TypeScript.
