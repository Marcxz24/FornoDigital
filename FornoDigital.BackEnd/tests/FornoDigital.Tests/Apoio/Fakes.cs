using System.Reflection;
using FornoDigitalDomain.Entities.Clientes;
using FornoDigitalDomain.Entities.Cupons;
using FornoDigitalDomain.Entities.Ofertas;
using FornoDigitalDomain.Entities.Produtos;
using FornoDigitalDomain.Repositories.Clientes;
using FornoDigitalDomain.Repositories.Cupons;
using FornoDigitalDomain.Repositories.Ofertas;
using FornoDigitalDomain.Repositories.Produtos;

namespace FornoDigital.Tests.Apoio
{
    /// <summary>
    /// Relógio fixo para os testes.
    /// </summary>
    internal sealed class RelogioFixo(DateTime agoraUtc) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(agoraUtc, TimeSpan.Zero);
    }

    /// <summary>
    /// Define valores de propriedades com setter privado (saldo, contadores) nos testes.
    /// </summary>
    internal static class Definir
    {
        public static T Propriedade<T>(T objeto, string nome, object valor)
        {
            var propriedade = typeof(T).GetProperty(nome, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                ?? throw new InvalidOperationException($"Propriedade {nome} não encontrada.");

            propriedade.SetValue(objeto, valor);
            return objeto;
        }
    }

    internal sealed class ClienteRepositoryFake : IClienteRepository
    {
        public List<Cliente> Clientes { get; } = [];

        public Task<Cliente?> ObterPorIdAsync(Guid id) => Task.FromResult(Clientes.FirstOrDefault(c => c.Id == id));
        public Task<Cliente?> ObterPorCpfAsync(string cpf) => Task.FromResult<Cliente?>(null);
        public Task<Cliente?> ObterPorEmailAsync(string email) => Task.FromResult<Cliente?>(null);
        public Task<Cliente?> ObterPorTelefoneAsync(string telefone) => Task.FromResult<Cliente?>(null);
        public Task<IReadOnlyList<Cliente>> ObterTodosAsync() => Task.FromResult<IReadOnlyList<Cliente>>(Clientes);
        public Task AdicionarAsync(Cliente cliente) { Clientes.Add(cliente); return Task.CompletedTask; }
        public Task AtualizarAsync(Cliente cliente) => Task.CompletedTask;
        public Task<bool> ExisteCpfAsync(string cpf) => Task.FromResult(false);
        public Task RemoverAsync(Cliente cliente) { Clientes.Remove(cliente); return Task.CompletedTask; }
    }

    internal sealed class ProdutoRepositoryFake : IProdutoRepository
    {
        public List<Produto> Produtos { get; } = [];

        public Task<Produto?> ObterPorIdAsync(Guid id) => Task.FromResult(Produtos.FirstOrDefault(p => p.Id == id));
        public Task<bool> ExisteComNomeAsync(string nome, Guid? ignorarProdutoId = null) => Task.FromResult(false);
        public Task<IReadOnlyList<string>> ObterCodigosBarrasEmUsoAsync(
            IReadOnlyCollection<string> codigosBarras, Guid? produtoId = null, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<string>>([]);
        public Task<IReadOnlyList<Produto>> ObterTodosAsync() => Task.FromResult<IReadOnlyList<Produto>>(Produtos);
        public Task AdicionarAsync(Produto produto) { Produtos.Add(produto); return Task.CompletedTask; }
        public Task AtualizarAsync(Produto produto) => Task.CompletedTask;
        public Task RemoverAsync(Produto produto) { Produtos.Remove(produto); return Task.CompletedTask; }
    }

    internal sealed class OfertaRepositoryFake : IOfertaRepository
    {
        public List<Oferta> Ofertas { get; } = [];

        public Dictionary<(Guid OfertaId, Guid ClienteId), decimal> CompradoPorCliente { get; } = new();

        public Task<Oferta?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(Ofertas.FirstOrDefault(o => o.Id == id));
        public Task AdicionarAsync(Oferta oferta, CancellationToken cancellationToken = default) { Ofertas.Add(oferta); return Task.CompletedTask; }
        public Task AtualizarAsync(Oferta oferta, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<bool> ExisteConflitoAsync(Guid produtoId, DateTime inicioUtc, DateTime fimUtc, Guid? ignorarOfertaId, CancellationToken cancellationToken = default) =>
            Task.FromResult(false);
        public Task<IReadOnlyList<Oferta>> ObterVigentesAsync(IReadOnlyCollection<Guid> produtoIds, DateTime agoraUtc, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<Oferta>>(Ofertas
                .Where(o => produtoIds.Contains(o.ProdutoId) && o.ObterSituacao(agoraUtc) == FornoDigitalDomain.Enums.Ofertas.SituacaoOferta.Ativa)
                .ToList());
        public Task<decimal> ObterQuantidadeCompradaPorClienteAsync(Guid ofertaId, Guid clienteId, CancellationToken cancellationToken = default) =>
            Task.FromResult(CompradoPorCliente.GetValueOrDefault((ofertaId, clienteId)));
        public Task<bool> ReservarQuantidadeAsync(Guid ofertaId, decimal quantidade, CancellationToken cancellationToken = default) =>
            Task.FromResult(true);
    }

    internal sealed class CupomRepositoryFake : ICupomRepository
    {
        public List<Cupom> Cupons { get; } = [];

        public Task<Cupom?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(Cupons.FirstOrDefault(c => c.Id == id));
        public Task<Cupom?> ObterPorCodigoAsync(string codigoNormalizado, CancellationToken cancellationToken = default) =>
            Task.FromResult(Cupons.FirstOrDefault(c => c.Codigo == codigoNormalizado));
        public Task<bool> ExisteCodigoAsync(string codigoNormalizado, CancellationToken cancellationToken = default) =>
            Task.FromResult(Cupons.Any(c => c.Codigo == codigoNormalizado));
        public Task AdicionarAsync(Cupom cupom, CancellationToken cancellationToken = default) { Cupons.Add(cupom); return Task.CompletedTask; }
        public Task AtualizarAsync(Cupom cupom, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<int> ContarUtilizacoesDoClienteAsync(Guid cupomId, Guid clienteId, CancellationToken cancellationToken = default) =>
            Task.FromResult(0);
        public Task<bool> ReservarUtilizacaoAsync(Guid cupomId, CancellationToken cancellationToken = default) => Task.FromResult(true);
        public Task AdicionarUtilizacaoAsync(UtilizacaoCupom utilizacao, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }
}
