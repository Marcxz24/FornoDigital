using FornoDigitalDomain.Entities.Cupons;
using FornoDigitalDomain.Entities.Fidelidade;
using FornoDigitalDomain.Entities.Ofertas;
using FornoDigitalDomain.Entities.Produtos;
using FornoDigitalDomain.Repositories.Clientes;
using FornoDigitalDomain.Repositories.Cupons;
using FornoDigitalDomain.Repositories.Ofertas;
using FornoDigitalDomain.Repositories.Produtos;

namespace FornoDigitalApplication.Vendas.Precificacao
{
    /// <summary>
    /// Calcula os valores de uma venda a partir do cadastro: preço dos produtos, ofertas do dia,
    /// cupom, desconto manual e pontos de fidelidade. É usado tanto na prévia exibida no caixa
    /// quanto no registro da venda, para que a regra exista em um único lugar.
    /// </summary>
    /// <remarks>
    /// Ordem de aplicação: primeiro as ofertas (no preço do item), depois o cupom (sobre o subtotal),
    /// o desconto manual e, por último, os pontos. Os pontos ganhos são calculados sobre o total pago.
    /// </remarks>
    public sealed class ServicoPrecificacaoVenda
    {
        private readonly IClienteRepository _clienteRepository;
        private readonly IProdutoRepository _produtoRepository;
        private readonly IOfertaRepository _ofertaRepository;
        private readonly ICupomRepository _cupomRepository;
        private readonly PoliticaFidelidade _politicaFidelidade;
        private readonly TimeProvider _relogio;

        /// <summary>
        /// Inicializa o serviço com os repositórios e a política de fidelidade em vigor.
        /// </summary>
        public ServicoPrecificacaoVenda(
            IClienteRepository clienteRepository,
            IProdutoRepository produtoRepository,
            IOfertaRepository ofertaRepository,
            ICupomRepository cupomRepository,
            PoliticaFidelidade politicaFidelidade,
            TimeProvider relogio)
        {
            _clienteRepository = clienteRepository;
            _produtoRepository = produtoRepository;
            _ofertaRepository = ofertaRepository;
            _cupomRepository = cupomRepository;
            _politicaFidelidade = politicaFidelidade;
            _relogio = relogio;
        }

        /// <summary>
        /// Calcula a venda.
        /// </summary>
        /// <param name="entrada">Itens, cliente e descontos pedidos.</param>
        /// <param name="exigirValidos">
        /// <c>true</c> no registro: cupom, resgate ou estoque inválidos interrompem a operação.
        /// <c>false</c> na prévia: o cupom ou o resgate inválidos são ignorados e o motivo é devolvido.
        /// </param>
        /// <param name="cancellationToken">Token de cancelamento.</param>
        /// <exception cref="ArgumentException">Itens, quantidades ou desconto manual inválidos.</exception>
        /// <exception cref="KeyNotFoundException">Cliente ou produto inexistente.</exception>
        /// <exception cref="InvalidOperationException">
        /// Produto indisponível; no registro, também cupom, resgate ou estoque inválidos.
        /// </exception>
        public async Task<PrecificacaoVenda> CalcularAsync(
            EntradaPrecificacaoVenda entrada,
            bool exigirValidos,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(entrada);

            if (entrada.Itens is null || entrada.Itens.Count == 0)
            {
                throw new ArgumentException("A venda deve possuir pelo menos um item.", nameof(entrada));
            }

            var agoraUtc = _relogio.GetUtcNow().UtcDateTime;
            var clienteIdentificado = entrada.ClienteId is not null;
            var saldoPontos = await ObterSaldoClienteAsync(entrada.ClienteId);
            var avisos = new List<string>();

            // Agrupa linhas repetidas do mesmo produto para aplicar limites de oferta e estoque uma única vez.
            var pedidos = AgruparItens(entrada.Itens);
            var produtos = await CarregarProdutosAsync(pedidos.Keys, cancellationToken);
            var ofertas = await CarregarOfertasAsync(produtos, agoraUtc, cancellationToken);

            var itens = new List<ItemPrecificado>();

            foreach (var (produtoId, quantidade) in pedidos)
            {
                var produto = produtos[produtoId];

                if (produto.ControlaEstoque && (produto.QuantidadeEstoque ?? 0m) < quantidade)
                {
                    var mensagem = $"Estoque insuficiente para o produto '{produto.Nome}'.";

                    if (exigirValidos)
                    {
                        throw new InvalidOperationException(mensagem);
                    }

                    avisos.Add(mensagem);
                }

                var quantidadePromocional = 0m;
                ofertas.TryGetValue(produtoId, out var oferta);

                if (oferta is not null)
                {
                    var jaComprado = entrada.ClienteId is Guid clienteId && oferta.LimitePorCliente is not null
                        ? await _ofertaRepository.ObterQuantidadeCompradaPorClienteAsync(oferta.Id, clienteId, cancellationToken)
                        : 0m;

                    quantidadePromocional = oferta.CalcularQuantidadePromocional(quantidade, clienteIdentificado, jaComprado);

                    if (quantidadePromocional == 0m && oferta.LimitePorCliente is not null && !clienteIdentificado)
                    {
                        avisos.Add($"A oferta '{oferta.Titulo}' exige cliente identificado.");
                    }
                }

                if (oferta is not null && quantidadePromocional > 0m)
                {
                    itens.Add(CriarItem(produto, quantidadePromocional, oferta));
                }

                var quantidadeNormal = quantidade - quantidadePromocional;

                if (quantidadeNormal > 0m)
                {
                    itens.Add(CriarItem(produto, quantidadeNormal, oferta: null));
                }
            }

            var subtotal = itens.Sum(item => item.Subtotal);
            var descontoOfertas = itens.Sum(item => item.DescontoOferta);

            var (cupom, descontoCupom, mensagemCupom) = await AplicarCupomAsync(
                entrada.CodigoCupom, entrada.ClienteId, subtotal, agoraUtc, exigirValidos, cancellationToken);

            ValidarDescontoManual(entrada.DescontoManual, subtotal - descontoCupom);

            // Os pontos só podem cobrir o valor que sobra depois do cupom e do desconto manual.
            var valorBasePontos = subtotal - descontoCupom - entrada.DescontoManual;
            var maximoResgatavel = clienteIdentificado
                ? _politicaFidelidade.CalcularMaximoResgatavel(saldoPontos, valorBasePontos)
                : 0;

            var (pontosResgatados, descontoPontos, mensagemPontos) = AplicarPontos(
                entrada.PontosResgatar, clienteIdentificado, saldoPontos, valorBasePontos, exigirValidos);

            var total = valorBasePontos - descontoPontos;
            var pontosGanhos = clienteIdentificado ? _politicaFidelidade.CalcularPontosGanhos(total) : 0;

            return new PrecificacaoVenda
            {
                Itens = itens,
                SubtotalSemOfertas = subtotal + descontoOfertas,
                DescontoOfertas = descontoOfertas,
                Subtotal = subtotal,
                CupomId = cupom?.Id,
                CodigoCupom = cupom?.Codigo,
                DescontoCupom = descontoCupom,
                MensagemCupom = mensagemCupom,
                DescontoManual = entrada.DescontoManual,
                PontosResgatados = pontosResgatados,
                DescontoPontos = descontoPontos,
                MensagemPontos = mensagemPontos,
                Total = total,
                PontosGanhos = pontosGanhos,
                SaldoPontosCliente = saldoPontos,
                MaximoPontosResgataveis = maximoResgatavel,
                PontosMinimosResgate = _politicaFidelidade.PontosMinimosResgate,
                ValorPorPonto = _politicaFidelidade.ValorPorPonto,
                Avisos = avisos
            };
        }

        private async Task<int> ObterSaldoClienteAsync(Guid? clienteId)
        {
            if (clienteId is not Guid id)
            {
                return 0;
            }

            if (id == Guid.Empty)
            {
                throw new ArgumentException("O identificador do cliente não pode ser vazio.", nameof(clienteId));
            }

            var cliente = await _clienteRepository.ObterPorIdAsync(id)
                ?? throw new KeyNotFoundException($"Cliente com ID {id} não encontrado.");

            return cliente.SaldoPontos;
        }

        private static Dictionary<Guid, decimal> AgruparItens(IEnumerable<ItemPedidoVenda> itens)
        {
            var pedidos = new Dictionary<Guid, decimal>();

            foreach (var item in itens)
            {
                if (item is null || item.ProdutoId == Guid.Empty)
                {
                    throw new ArgumentException("O identificador do produto não pode ser vazio.");
                }

                if (item.Quantidade <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(item.Quantidade), "A quantidade deve ser maior que zero.");
                }

                if (item.Quantidade != decimal.Round(item.Quantidade, 3))
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(item.Quantidade),
                        "A quantidade deve ter no máximo três casas decimais.");
                }

                pedidos[item.ProdutoId] = pedidos.GetValueOrDefault(item.ProdutoId) + item.Quantidade;
            }

            return pedidos;
        }

        private async Task<Dictionary<Guid, Produto>> CarregarProdutosAsync(
            IEnumerable<Guid> produtoIds,
            CancellationToken cancellationToken)
        {
            var produtos = new Dictionary<Guid, Produto>();

            foreach (var produtoId in produtoIds)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var produto = await _produtoRepository.ObterPorIdAsync(produtoId)
                    ?? throw new KeyNotFoundException($"Produto com ID {produtoId} não encontrado.");

                if (!produto.Disponivel)
                {
                    throw new InvalidOperationException($"O produto '{produto.Nome}' está indisponível para venda.");
                }

                produtos[produtoId] = produto;
            }

            return produtos;
        }

        /// <summary>
        /// Escolhe, para cada produto, a oferta vigente com o menor preço.
        /// Ofertas cujo preço deixou de ser menor que o preço atual do produto são ignoradas.
        /// </summary>
        private async Task<Dictionary<Guid, Oferta>> CarregarOfertasAsync(
            Dictionary<Guid, Produto> produtos,
            DateTime agoraUtc,
            CancellationToken cancellationToken)
        {
            var vigentes = await _ofertaRepository.ObterVigentesAsync(produtos.Keys.ToList(), agoraUtc, cancellationToken);

            return vigentes
                .Where(oferta => produtos.TryGetValue(oferta.ProdutoId, out var produto)
                    && oferta.PrecoPromocional < produto.Preco)
                .GroupBy(oferta => oferta.ProdutoId)
                .ToDictionary(grupo => grupo.Key, grupo => grupo.OrderBy(oferta => oferta.PrecoPromocional).First());
        }

        private static ItemPrecificado CriarItem(Produto produto, decimal quantidade, Oferta? oferta)
        {
            var preco = oferta?.PrecoPromocional ?? produto.Preco;
            var subtotal = decimal.Round(quantidade * preco, 2, MidpointRounding.AwayFromZero);
            var subtotalOriginal = decimal.Round(quantidade * produto.Preco, 2, MidpointRounding.AwayFromZero);

            return new ItemPrecificado(
                ProdutoId: produto.Id,
                NomeProduto: produto.Nome,
                Quantidade: quantidade,
                PrecoUnitario: preco,
                PrecoOriginal: oferta is null ? null : produto.Preco,
                OfertaId: oferta?.Id,
                TituloOferta: oferta?.Titulo,
                Subtotal: subtotal,
                DescontoOferta: oferta is null ? 0m : subtotalOriginal - subtotal);
        }

        private async Task<(Cupom? Cupom, decimal Desconto, string? Mensagem)> AplicarCupomAsync(
            string? codigoDigitado,
            Guid? clienteId,
            decimal subtotal,
            DateTime agoraUtc,
            bool exigirValido,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(codigoDigitado))
            {
                return (null, 0m, null);
            }

            var codigo = Cupom.NormalizarCodigo(codigoDigitado);
            var cupom = await _cupomRepository.ObterPorCodigoAsync(codigo, cancellationToken);
            string? motivo;

            if (cupom is null)
            {
                motivo = "Cupom não encontrado.";
            }
            else
            {
                var utilizacoesCliente = clienteId is Guid id && cupom.LimitePorCliente is not null
                    ? await _cupomRepository.ContarUtilizacoesDoClienteAsync(cupom.Id, id, cancellationToken)
                    : 0;

                motivo = cupom.ValidarUso(agoraUtc, subtotal, clienteId is not null, utilizacoesCliente);
            }

            if (motivo is not null)
            {
                if (exigirValido)
                {
                    throw new InvalidOperationException(motivo);
                }

                return (null, 0m, motivo);
            }

            return (cupom, cupom!.CalcularDesconto(subtotal), null);
        }

        private static void ValidarDescontoManual(decimal desconto, decimal maximo)
        {
            if (desconto < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(desconto), "O desconto não pode ser negativo.");
            }

            if (desconto != decimal.Round(desconto, 2))
            {
                throw new ArgumentOutOfRangeException(nameof(desconto), "O desconto deve ter no máximo duas casas decimais.");
            }

            if (desconto > maximo)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(desconto),
                    "O desconto manual não pode ser maior que o valor da venda após o cupom.");
            }
        }

        private (int Pontos, decimal Desconto, string? Mensagem) AplicarPontos(
            int pontosPedidos,
            bool clienteIdentificado,
            int saldo,
            decimal valorBase,
            bool exigirValido)
        {
            if (pontosPedidos == 0)
            {
                return (0, 0m, null);
            }

            try
            {
                if (pontosPedidos < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(pontosPedidos), "Os pontos não podem ser negativos.");
                }

                if (!clienteIdentificado)
                {
                    throw new InvalidOperationException("Identifique o cliente para usar pontos de fidelidade.");
                }

                _politicaFidelidade.ValidarResgate(pontosPedidos, saldo, valorBase);
            }
            catch (InvalidOperationException exception) when (!exigirValido)
            {
                return (0, 0m, exception.Message);
            }

            return (pontosPedidos, _politicaFidelidade.CalcularDescontoResgate(pontosPedidos), null);
        }
    }
}
