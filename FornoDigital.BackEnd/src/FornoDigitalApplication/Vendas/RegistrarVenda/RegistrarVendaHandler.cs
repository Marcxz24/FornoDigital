using FornoDigitalApplication.Common.Transacoes;
using FornoDigitalApplication.Vendas.Precificacao;
using FornoDigitalDomain.Entities.Cupons;
using FornoDigitalDomain.Entities.Entregas;
using FornoDigitalDomain.Entities.Fidelidade;
using FornoDigitalDomain.Entities.Vendas;
using FornoDigitalDomain.Repositories.Cupons;
using FornoDigitalDomain.Repositories.Entregas;
using FornoDigitalDomain.Repositories.Fidelidade;
using FornoDigitalDomain.Repositories.Ofertas;
using FornoDigitalDomain.Repositories.Produtos;
using FornoDigitalDomain.Repositories.Vendas;

namespace FornoDigitalApplication.Vendas.RegistrarVenda
{
    /// <summary>
    /// Executa o caso de uso de registro de uma venda.
    /// Em uma única transação: calcula os valores pelo cadastro, grava a venda e os itens,
    /// baixa o estoque, consome a quantidade das ofertas e o uso do cupom, movimenta os
    /// pontos de fidelidade e cria a entrega. Se qualquer etapa falhar, nada é gravado.
    /// </summary>
    public sealed class RegistrarVendaHandler
    {
        private readonly ServicoPrecificacaoVenda _servicoPrecificacao;
        private readonly IProdutoRepository _produtoRepository;
        private readonly IVendaRepository _vendaRepository;
        private readonly IOfertaRepository _ofertaRepository;
        private readonly ICupomRepository _cupomRepository;
        private readonly IMovimentacaoPontosRepository _movimentacaoPontosRepository;
        private readonly IEntregaRepository _entregaRepository;
        private readonly IEntregadorRepository _entregadorRepository;
        private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;

        /// <summary>
        /// Inicializa o handler com os serviços e repositórios envolvidos no registro.
        /// </summary>
        public RegistrarVendaHandler(
            ServicoPrecificacaoVenda servicoPrecificacao,
            IProdutoRepository produtoRepository,
            IVendaRepository vendaRepository,
            IOfertaRepository ofertaRepository,
            ICupomRepository cupomRepository,
            IMovimentacaoPontosRepository movimentacaoPontosRepository,
            IEntregaRepository entregaRepository,
            IEntregadorRepository entregadorRepository,
            IUnidadeDeTrabalho unidadeDeTrabalho)
        {
            _servicoPrecificacao = servicoPrecificacao;
            _produtoRepository = produtoRepository;
            _vendaRepository = vendaRepository;
            _ofertaRepository = ofertaRepository;
            _cupomRepository = cupomRepository;
            _movimentacaoPontosRepository = movimentacaoPontosRepository;
            _entregaRepository = entregaRepository;
            _entregadorRepository = entregadorRepository;
            _unidadeDeTrabalho = unidadeDeTrabalho;
        }

        /// <summary>
        /// Registra a venda.
        /// </summary>
        /// <exception cref="ArgumentException">Itens, quantidades, descontos ou dados de entrega inválidos.</exception>
        /// <exception cref="KeyNotFoundException">Cliente, produto ou entregador inexistente.</exception>
        /// <exception cref="InvalidOperationException">
        /// Produto indisponível, estoque insuficiente, cupom inválido ou esgotado,
        /// oferta esgotada durante o registro, pontos insuficientes ou entregador inativo.
        /// </exception>
        public Task<VendaRegistrada> RegistrarAsync(
            RegistrarVendaCommand command,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(command);

            return _unidadeDeTrabalho.ExecutarEmTransacaoAsync(
                () => RegistrarNaTransacaoAsync(command, cancellationToken),
                cancellationToken);
        }

        private async Task<VendaRegistrada> RegistrarNaTransacaoAsync(
            RegistrarVendaCommand command,
            CancellationToken cancellationToken)
        {
            // Requisição repetida (por exemplo, após falha de rede): devolve a venda existente.
            if (command.ChaveIdempotencia is Guid chave && chave != Guid.Empty)
            {
                var existente = await _vendaRepository.ObterPorChaveIdempotenciaAsync(chave, cancellationToken);

                if (existente is not null)
                {
                    var entregaExistente = await _entregaRepository.ObterPorVendaAsync(existente.Id, cancellationToken);
                    return new VendaRegistrada(existente, entregaExistente, JaRegistrada: true);
                }
            }

            var precificacao = await _servicoPrecificacao.CalcularAsync(
                new EntradaPrecificacaoVenda(
                    command.ClienteId,
                    (command.Itens ?? []).Select(item => new ItemPedidoVenda(item.ProdutoId, item.Quantidade)).ToList(),
                    command.CodigoCupom,
                    command.Desconto,
                    command.PontosResgatar),
                exigirValidos: true,
                cancellationToken);

            var venda = MontarVenda(command, precificacao);

            await BaixarEstoqueAsync(precificacao);

            // Grava a venda, os itens e o estoque. A transação ainda não foi confirmada.
            await _vendaRepository.AdicionarAsync(venda);

            await ConsumirOfertasAsync(precificacao, cancellationToken);
            await ConsumirCupomAsync(venda, precificacao, cancellationToken);
            await MovimentarPontosAsync(venda, cancellationToken);

            var entrega = await CriarEntregaAsync(venda, command.Entrega, cancellationToken);

            return new VendaRegistrada(venda, entrega, JaRegistrada: false);
        }

        private static Venda MontarVenda(RegistrarVendaCommand command, PrecificacaoVenda precificacao)
        {
            var venda = new Venda(command.FormaPagamento, command.ClienteId);

            if (command.ChaveIdempotencia is Guid chave && chave != Guid.Empty)
            {
                venda.DefinirChaveIdempotencia(chave);
            }

            foreach (var item in precificacao.Itens)
            {
                // Nome e preços vêm do cálculo feito sobre o cadastro, nunca do frontend.
                var itemVenda = item.OfertaId is Guid ofertaId && item.PrecoOriginal is decimal precoOriginal
                    ? ItemVenda.ComOferta(item.ProdutoId, item.NomeProduto, item.Quantidade, item.PrecoUnitario, precoOriginal, ofertaId)
                    : new ItemVenda(item.ProdutoId, item.NomeProduto, item.Quantidade, item.PrecoUnitario);

                venda.AdicionarItem(itemVenda);
            }

            venda.AplicarDescontos(
                descontoCupom: precificacao.DescontoCupom,
                codigoCupom: precificacao.CodigoCupom,
                descontoManual: precificacao.DescontoManual,
                descontoPontos: precificacao.DescontoPontos,
                pontosResgatados: precificacao.PontosResgatados);

            if (venda.Total != precificacao.Total)
            {
                // Proteção contra divergência entre o cálculo e as regras da entidade.
                throw new InvalidOperationException("Não foi possível conferir o total da venda. Tente novamente.");
            }

            venda.RegistrarPontosGanhos(precificacao.PontosGanhos);

            return venda;
        }

        private async Task BaixarEstoqueAsync(PrecificacaoVenda precificacao)
        {
            foreach (var grupo in precificacao.Itens.GroupBy(item => item.ProdutoId))
            {
                var produto = await _produtoRepository.ObterPorIdAsync(grupo.Key)
                    ?? throw new KeyNotFoundException($"Produto com ID {grupo.Key} não encontrado.");

                if (!produto.ControlaEstoque)
                {
                    continue;
                }

                var quantidade = grupo.Sum(item => item.Quantidade);
                var estoqueAtual = produto.QuantidadeEstoque ?? 0m;

                if (estoqueAtual < quantidade)
                {
                    throw new InvalidOperationException($"Estoque insuficiente para o produto '{produto.Nome}'.");
                }

                produto.AjustarEstoque(estoqueAtual - quantidade);
            }
        }

        private async Task ConsumirOfertasAsync(PrecificacaoVenda precificacao, CancellationToken cancellationToken)
        {
            var consumos = precificacao.Itens
                .Where(item => item.OfertaId is not null)
                .GroupBy(item => (Id: item.OfertaId!.Value, item.TituloOferta));

            foreach (var consumo in consumos)
            {
                // A reserva é atômica: só soma a quantidade se ainda houver saldo na oferta.
                var reservado = await _ofertaRepository.ReservarQuantidadeAsync(
                    consumo.Key.Id,
                    consumo.Sum(item => item.Quantidade),
                    cancellationToken);

                if (!reservado)
                {
                    throw new InvalidOperationException(
                        $"A oferta '{consumo.Key.TituloOferta}' acabou de esgotar. Recalcule a venda.");
                }
            }
        }

        private async Task ConsumirCupomAsync(
            Venda venda,
            PrecificacaoVenda precificacao,
            CancellationToken cancellationToken)
        {
            if (precificacao.CupomId is not Guid cupomId)
            {
                return;
            }

            // A reserva é atômica: só incrementa se o limite global ainda não foi atingido.
            if (!await _cupomRepository.ReservarUtilizacaoAsync(cupomId, cancellationToken))
            {
                throw new InvalidOperationException("Este cupom atingiu o limite de utilizações.");
            }

            await _cupomRepository.AdicionarUtilizacaoAsync(
                new UtilizacaoCupom(cupomId, venda.Id, venda.ClienteId, venda.DescontoCupom),
                cancellationToken);
        }

        private async Task MovimentarPontosAsync(Venda venda, CancellationToken cancellationToken)
        {
            if (venda.ClienteId is not Guid clienteId)
            {
                return;
            }

            if (venda.PontosResgatados > 0)
            {
                var resgate = MovimentacaoPontos.Resgate(clienteId, venda.Id, venda.PontosResgatados);

                if (!await _movimentacaoPontosRepository.RegistrarAsync(resgate, cancellationToken))
                {
                    throw new InvalidOperationException("O cliente não possui pontos suficientes para este resgate.");
                }
            }

            if (venda.PontosGanhos > 0)
            {
                var acumulo = MovimentacaoPontos.Acumulo(clienteId, venda.Id, venda.PontosGanhos);
                await _movimentacaoPontosRepository.RegistrarAsync(acumulo, cancellationToken);
            }
        }

        private async Task<Entrega?> CriarEntregaAsync(
            Venda venda,
            DadosEntregaCommand? dados,
            CancellationToken cancellationToken)
        {
            if (dados is null)
            {
                return null;
            }

            if (dados.EntregadorId is Guid entregadorId)
            {
                var entregador = await _entregadorRepository.ObterPorIdAsync(entregadorId, cancellationToken)
                    ?? throw new KeyNotFoundException("Entregador não encontrado.");

                if (!entregador.Ativo)
                {
                    throw new InvalidOperationException($"O entregador '{entregador.Nome}' está inativo.");
                }
            }

            var entrega = new Entrega(
                vendaId: venda.Id,
                cep: dados.Cep,
                rua: dados.Rua,
                numero: dados.Numero,
                complemento: dados.Complemento,
                bairro: dados.Bairro,
                cidade: dados.Cidade,
                referencia: dados.Referencia,
                telefoneContato: dados.TelefoneContato,
                observacoes: dados.Observacoes,
                entregadorId: dados.EntregadorId);

            await _entregaRepository.AdicionarAsync(entrega, cancellationToken);

            return entrega;
        }
    }
}
