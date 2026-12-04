// Importa o contexto do banco de dados do projeto.
// Importa os namespaces dos serviços e repositórios do projeto.
using FornoDigitalApi.Configuracoes;
using FornoDigitalApplication.Autenticacao;
using FornoDigitalApplication.Clientes.CadastrarCliente;
using FornoDigitalApplication.Clientes.EditarCliente;
using FornoDigitalApplication.Clientes.ExcluirCliente;
using FornoDigitalApplication.Clientes.ListarCliente;
using FornoDigitalApplication.Clientes.ListarClientesPaginado;
using FornoDigitalApplication.Common.Transacoes;
using FornoDigitalApplication.Cupons.AlterarStatusCupom;
using FornoDigitalApplication.Cupons.CadastrarCupom;
using FornoDigitalApplication.Cupons.Comum;
using FornoDigitalApplication.Cupons.EditarCupom;
using FornoDigitalApplication.Cupons.ListarCuponsPaginado;
using FornoDigitalApplication.Cupons.ListarUtilizacoesCupom;
using FornoDigitalApplication.Entregadores.AlterarStatusEntregador;
using FornoDigitalApplication.Entregadores.CadastrarEntregador;
using FornoDigitalApplication.Entregadores.EditarEntregador;
using FornoDigitalApplication.Entregadores.ListarEntregadores;
using FornoDigitalApplication.Entregas.AtribuirEntregador;
using FornoDigitalApplication.Entregas.AtualizarStatusEntrega;
using FornoDigitalApplication.Entregas.Comum;
using FornoDigitalApplication.Entregas.ListarEntregasPaginado;
using FornoDigitalApplication.Entregas.ObterEntregaDaVenda;
using FornoDigitalApplication.Entregas.ObterResumoEntregas;
using FornoDigitalApplication.Fidelidade.AjustarPontos;
using FornoDigitalApplication.Fidelidade.Comum;
using FornoDigitalApplication.Fidelidade.ListarClientesFidelidade;
using FornoDigitalApplication.Fidelidade.ObterExtratoFidelidade;
using FornoDigitalApplication.Funcionarios.AlterarStatusFuncionario;
using FornoDigitalApplication.Funcionarios.CadastrarFuncionario;
using FornoDigitalApplication.Funcionarios.Comum;
using FornoDigitalApplication.Funcionarios.CriarContaFuncionario;
using FornoDigitalApplication.Funcionarios.DefinirFuncoesFuncionario;
using FornoDigitalApplication.Funcionarios.EditarFuncionario;
using FornoDigitalApplication.Funcionarios.ListarFuncionariosPaginado;
using FornoDigitalApplication.Funcionarios.ObterFuncionario;
using FornoDigitalApplication.Funcionarios.RedefinirSenhaFuncionario;
using FornoDigitalApplication.Ofertas.CadastrarOferta;
using FornoDigitalApplication.Ofertas.CancelarOferta;
using FornoDigitalApplication.Ofertas.Comum;
using FornoDigitalApplication.Ofertas.EditarOferta;
using FornoDigitalApplication.Ofertas.ListarOfertasPaginado;
using FornoDigitalApplication.Ofertas.ListarOfertasVigentes;
using FornoDigitalApplication.Produtos.AlterarDisponibilidadeProduto;
using FornoDigitalApplication.Produtos.AlterarFavoritoProduto;
using FornoDigitalApplication.Produtos.CadastrarProduto;
using FornoDigitalApplication.Produtos.EditarProduto;
using FornoDigitalApplication.Produtos.ListarProdutos;
using FornoDigitalApplication.Produtos.ListarProdutosFavoritos;
using FornoDigitalApplication.Produtos.ListarProdutosPaginado;
using FornoDigitalApplication.Produtos.RemoverCodigoBarrasProduto;
using FornoDigitalApplication.Vendas.CalcularVenda;
using FornoDigitalApplication.Vendas.ListarVendas;
using FornoDigitalApplication.Vendas.ObterVenda;
using FornoDigitalApplication.Vendas.ObterIndicadoresVendas;
using FornoDigitalApplication.Vendas.Precificacao;
using FornoDigitalApplication.Vendas.RegistrarVenda;
using FornoDigitalDomain.Entities.Fidelidade;
using FornoDigitalDomain.Repositories.Clientes;
using FornoDigitalDomain.Repositories.Cupons;
using FornoDigitalDomain.Repositories.Entregas;
using FornoDigitalDomain.Repositories.Fidelidade;
using FornoDigitalDomain.Repositories.Funcionarios;
using FornoDigitalDomain.Repositories.Ofertas;
using FornoDigitalDomain.Repositories.Produtos;
using FornoDigitalDomain.Repositories.Vendas;
using FornoDigitalInfrastructure.Data;
using FornoDigitalInfrastructure.Data.Interceptadores;
using FornoDigitalInfrastructure.Data.Transacoes;
using FornoDigitalInfrastructure.Identidade;
using FornoDigitalInfrastructure.Repositories.Clientes;
using FornoDigitalInfrastructure.Repositories.Cupons;
using FornoDigitalInfrastructure.Repositories.Entregas;
using FornoDigitalInfrastructure.Repositories.Fidelidade;
using FornoDigitalInfrastructure.Repositories.Funcionarios;
using FornoDigitalInfrastructure.Repositories.Ofertas;
using FornoDigitalInfrastructure.Repositories.Produtos;
using FornoDigitalInfrastructure.Repositories.Vendas;
// Importa os recursos do Entity Framework Core.
using Microsoft.EntityFrameworkCore;
// Usando reflection para carregar assemblies, se necessário.
using System.Reflection;

// Cria o construtor da aplicação Web e carrega configurações,
// serviços e variáveis de ambiente.
var builder = WebApplication.CreateBuilder(args);

// Lê a string de conexão chamada "FornoDigitalConnection"
// definida nos arquivos de configuração.
var connectionString = builder.Configuration
    .GetConnectionString("FornoDigitalConnection");

// Registra a autenticação (Identity + cookie), as políticas de acesso
// e o serviço que informa qual funcionário está autenticado.
builder.Services.AdicionarAutenticacaoEAutorizacao();

// Interceptador que grava automaticamente quem criou ou alterou cada registro.
builder.Services.AddSingleton<AuditoriaInterceptor>();

// Registra o contexto do Entity Framework Core na aplicação,
// configura o SQLite como banco de dados e adiciona o interceptador de auditoria.
builder.Services.AddDbContext<FornoDigitalDbContext>((serviceProvider, options) =>
    options
        .UseSqlite(connectionString)
        .AddInterceptors(serviceProvider.GetRequiredService<AuditoriaInterceptor>()));

// Registra suporte para criação de controllers.
builder.Services.AddControllers();

// Registra a descoberta dos endpoints da API.
builder.Services.AddEndpointsApiExplorer();

// Registra os serviços necessários para gerar a documentação Swagger.
builder.Services.AddSwaggerGen(options =>
{
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    options.IncludeXmlComments(xmlPath);
});

// Registra o repositório de clientes e o handler de cadastro de clientes
// -- Representa todos os serviços relacionados à entidade Cliente.
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<CadastrarClienteHandler>();
builder.Services.AddScoped<EditarClienteHandler>();
builder.Services.AddScoped<ExcluirClienteHandler>();
builder.Services.AddScoped<ListarClientesHandler>();
builder.Services.AddScoped<IClienteConsultaRepository, ClienteConsultaRepository>();
builder.Services.AddScoped<ListarClientesPaginadoHandler>();

// -- Representa todos os serviços relacionados à entidade Produto.
builder.Services.AddScoped<IProdutoRepository, ProdutoRepository>();
builder.Services.AddScoped<CadastrarProdutoHandler>();
builder.Services.AddScoped<ListarProdutosHandler>();
builder.Services.AddScoped<EditarProdutoHandler>();
builder.Services.AddScoped<AlterarDisponibilidadeProdutoHandler>();
builder.Services.AddScoped<RemoverCodigoBarrasProdutoHandler>();
builder.Services.AddScoped<IProdutoConsultaRepository, ProdutoConsultaRepository>();
builder.Services.AddScoped<ListarProdutosPaginadoHandler>();
builder.Services.AddScoped<AlterarFavoritoProdutoHandler>();
builder.Services.AddScoped<ListarProdutosFavoritosHandler>();

// -- Representa todos os serviços relacionados à entidade Venda
builder.Services.AddScoped<IVendaRepository, VendaRepository>();
builder.Services.AddScoped<ServicoPrecificacaoVenda>();
builder.Services.AddScoped<CalcularVendaHandler>();
builder.Services.AddScoped<RegistrarVendaHandler>();
builder.Services.AddScoped<ObterVendaHandler>();
builder.Services.AddScoped<ListarVendasHandler>();
builder.Services.AddScoped<ObterIndicadoresVendasHandler>();

// -- Representa todos os serviços relacionados a funcionários, contas de acesso e autenticação.
builder.Services.AddScoped<IServicoIdentidade, ServicoIdentidade>();
builder.Services.AddScoped<InicializadorIdentidade>();
builder.Services.AddScoped<IFuncionarioRepository, FuncionarioRepository>();
builder.Services.AddScoped<IFuncionarioConsultaRepository, FuncionarioConsultaRepository>();
builder.Services.AddScoped<ListarFuncionariosPaginadoHandler>();
builder.Services.AddScoped<ObterFuncionarioHandler>();
builder.Services.AddScoped<CadastrarFuncionarioHandler>();
builder.Services.AddScoped<EditarFuncionarioHandler>();
builder.Services.AddScoped<AlterarStatusFuncionarioHandler>();
builder.Services.AddScoped<CriarContaFuncionarioHandler>();
builder.Services.AddScoped<DefinirFuncoesFuncionarioHandler>();
builder.Services.AddScoped<RedefinirSenhaFuncionarioHandler>();

// -- Serviços compartilhados: relógio (UTC), transações e regras do programa de fidelidade.
// Para mudar a pontuação ou o resgate, altere PoliticaFidelidade.Padrao no domínio.
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton(PoliticaFidelidade.Padrao);
builder.Services.AddScoped<IUnidadeDeTrabalho, UnidadeDeTrabalho>();

// -- Entregas e entregadores.
builder.Services.AddScoped<IEntregaRepository, EntregaRepository>();
builder.Services.AddScoped<IEntregadorRepository, EntregadorRepository>();
builder.Services.AddScoped<IEntregaConsultaRepository, EntregaConsultaRepository>();
builder.Services.AddScoped<ListarEntregasPaginadoHandler>();
builder.Services.AddScoped<ObterResumoEntregasHandler>();
builder.Services.AddScoped<ObterEntregaDaVendaHandler>();
builder.Services.AddScoped<AtualizarStatusEntregaHandler>();
builder.Services.AddScoped<AtribuirEntregadorHandler>();
builder.Services.AddScoped<ListarEntregadoresHandler>();
builder.Services.AddScoped<CadastrarEntregadorHandler>();
builder.Services.AddScoped<EditarEntregadorHandler>();
builder.Services.AddScoped<AlterarStatusEntregadorHandler>();

// -- Programa de fidelidade.
builder.Services.AddScoped<IMovimentacaoPontosRepository, MovimentacaoPontosRepository>();
builder.Services.AddScoped<IFidelidadeConsultaRepository, FidelidadeConsultaRepository>();
builder.Services.AddScoped<ListarClientesFidelidadeHandler>();
builder.Services.AddScoped<ObterExtratoFidelidadeHandler>();
builder.Services.AddScoped<AjustarPontosHandler>();

// -- Ofertas do dia.
builder.Services.AddScoped<IOfertaRepository, OfertaRepository>();
builder.Services.AddScoped<IOfertaConsultaRepository, OfertaConsultaRepository>();
builder.Services.AddScoped<ListarOfertasPaginadoHandler>();
builder.Services.AddScoped<ListarOfertasVigentesHandler>();
builder.Services.AddScoped<CadastrarOfertaHandler>();
builder.Services.AddScoped<EditarOfertaHandler>();
builder.Services.AddScoped<CancelarOfertaHandler>();

// -- Cupons de desconto.
builder.Services.AddScoped<ICupomRepository, CupomRepository>();
builder.Services.AddScoped<ICupomConsultaRepository, CupomConsultaRepository>();
builder.Services.AddScoped<ListarCuponsPaginadoHandler>();
builder.Services.AddScoped<ListarUtilizacoesCupomHandler>();
builder.Services.AddScoped<CadastrarCupomHandler>();
builder.Services.AddScoped<EditarCupomHandler>();
builder.Services.AddScoped<AlterarStatusCupomHandler>();

// Cors (Cross-Origin Resource Sharing) é uma política de segurança que permite ou restringe recursos em uma página web sendo solicitados de outro domínio fora do domínio do qual o recurso foi servido. Aqui, estamos configurando uma política CORS para permitir que o frontend local (em http://localhost:5173) acesse a API sem restrições de cabeçalhos ou métodos HTTP.
// Com o proxy do Vite, o frontend chama a API pela mesma origem e o cookie de sessão não depende de CORS.
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendLocal", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Constrói a aplicação com os serviços configurados.
var app = builder.Build();

// Configura o Swagger somente quando a aplicação estiver
// executando no ambiente de desenvolvimento.
if (app.Environment.IsDevelopment())
{
    // Disponibiliza o documento OpenAPI gerado pelo Swagger.
    app.UseSwagger();

    // Disponibiliza a interface visual do Swagger UI.
    app.UseSwaggerUI();
}

// Redireciona requisições HTTP para HTTPS.
app.UseHttpsRedirection();

// Configura a política CORS para permitir que o frontend local acesse a API.
app.UseCors("FrontendLocal");

// Aplica o limite de tentativas no endpoint de login.
app.UseRateLimiter();

// Lê o cookie de sessão e identifica o funcionário (precisa vir antes da autorização).
app.UseAuthentication();

// Habilita o middleware de autorização.
app.UseAuthorization();

// Mapeia os controllers para que suas rotas fiquem disponíveis.
app.MapControllers();

// Cria as funções de acesso e, se ainda não houver administrador ativo,
// o primeiro administrador a partir da configuração segura (User Secrets / variáveis de ambiente).
using (var escopo = app.Services.CreateScope())
{
    var inicializador = escopo.ServiceProvider.GetRequiredService<InicializadorIdentidade>();
    await inicializador.InicializarAsync();
}

// Inicia a aplicação Web.
app.Run();