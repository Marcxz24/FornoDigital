using FornoDigitalDomain.Common;
using FornoDigitalDomain.Enums.Ofertas;

namespace FornoDigitalDomain.Entities.Ofertas
{
    /// <summary>
    /// Preço promocional de um produto durante um período.
    /// O preço original não é copiado: ele vem sempre do cadastro do produto.
    /// Um produto não pode ter duas ofertas com períodos sobrepostos (verificado no cadastro).
    /// </summary>
    public sealed class Oferta : EntityBase
    {
        /// <summary>Tamanho máximo do título.</summary>
        public const int TamanhoMaximoTitulo = 100;

        /// <summary>Tamanho máximo da descrição.</summary>
        public const int TamanhoMaximoDescricao = 300;

        /// <summary>Título exibido no PDV e na listagem.</summary>
        public string Titulo { get; private set; } = string.Empty;

        /// <summary>Descrição opcional.</summary>
        public string? Descricao { get; private set; }

        /// <summary>Produto em promoção.</summary>
        public Guid ProdutoId { get; private set; }

        /// <summary>Preço praticado durante a oferta.</summary>
        public decimal PrecoPromocional { get; private set; }

        /// <summary>Início da oferta (UTC, inclusivo).</summary>
        public DateTime InicioUtc { get; private set; }

        /// <summary>Encerramento da oferta (UTC, exclusivo).</summary>
        public DateTime FimUtc { get; private set; }

        /// <summary>Quantidade total vendida com o preço promocional; vazio para ilimitada.</summary>
        public decimal? QuantidadeLimite { get; private set; }

        /// <summary>
        /// Quantidade já vendida com o preço promocional.
        /// É atualizada pela infraestrutura de forma atômica no registro da venda.
        /// </summary>
        public decimal QuantidadeVendida { get; private set; }

        /// <summary>Quantidade máxima por cliente identificado; vazio para sem limite.</summary>
        public decimal? LimitePorCliente { get; private set; }

        /// <summary>Indica cancelamento manual.</summary>
        public bool Cancelada { get; private set; }

        /// <summary>Data e hora UTC do cancelamento.</summary>
        public DateTime? DataCancelamento { get; private set; }

        private Oferta()
        {
        }

        /// <summary>
        /// Cria uma oferta para o produto.
        /// </summary>
        /// <param name="titulo">Título da oferta.</param>
        /// <param name="descricao">Descrição opcional.</param>
        /// <param name="produtoId">Produto em promoção.</param>
        /// <param name="precoPromocional">Preço promocional.</param>
        /// <param name="precoOriginal">Preço atual do produto, usado para validar o desconto.</param>
        /// <param name="inicioUtc">Início (UTC).</param>
        /// <param name="fimUtc">Encerramento (UTC).</param>
        /// <param name="quantidadeLimite">Quantidade promocional total, opcional.</param>
        /// <param name="limitePorCliente">Limite por cliente, opcional.</param>
        public Oferta(
            string titulo,
            string? descricao,
            Guid produtoId,
            decimal precoPromocional,
            decimal precoOriginal,
            DateTime inicioUtc,
            DateTime fimUtc,
            decimal? quantidadeLimite,
            decimal? limitePorCliente)
        {
            if (produtoId == Guid.Empty)
            {
                throw new ArgumentException("O produto da oferta é obrigatório.", nameof(produtoId));
            }

            ProdutoId = produtoId;
            DefinirTextos(titulo, descricao);
            DefinirPreco(precoPromocional, precoOriginal);
            DefinirPeriodo(inicioUtc, fimUtc);
            DefinirLimites(quantidadeLimite, limitePorCliente);
        }

        /// <summary>
        /// Situação da oferta no momento informado.
        /// </summary>
        public SituacaoOferta ObterSituacao(DateTime agoraUtc) =>
            CalcularSituacao(Cancelada, InicioUtc, FimUtc, QuantidadeLimite, QuantidadeVendida, agoraUtc);

        /// <summary>
        /// Regra da situação da oferta, também usada pelas consultas que projetam os dados sem carregar a entidade.
        /// </summary>
        public static SituacaoOferta CalcularSituacao(
            bool cancelada,
            DateTime inicioUtc,
            DateTime fimUtc,
            decimal? quantidadeLimite,
            decimal quantidadeVendida,
            DateTime agoraUtc)
        {
            if (cancelada)
            {
                return SituacaoOferta.Cancelada;
            }

            if (agoraUtc < inicioUtc)
            {
                return SituacaoOferta.Agendada;
            }

            if (agoraUtc >= fimUtc)
            {
                return SituacaoOferta.Encerrada;
            }

            if (quantidadeLimite is decimal limite && quantidadeVendida >= limite)
            {
                return SituacaoOferta.Esgotada;
            }

            return SituacaoOferta.Ativa;
        }

        /// <summary>
        /// Quantidade promocional restante; <c>null</c> quando a oferta não tem limite.
        /// </summary>
        public decimal? QuantidadeRestante =>
            QuantidadeLimite is decimal limite ? Math.Max(0m, limite - QuantidadeVendida) : null;

        /// <summary>
        /// Calcula quantas unidades do pedido podem sair com o preço promocional,
        /// respeitando a quantidade restante e o limite por cliente.
        /// Sem cliente identificado, ofertas com limite por cliente não são aplicadas.
        /// </summary>
        /// <param name="quantidadeSolicitada">Quantidade do produto na venda.</param>
        /// <param name="clienteIdentificado">Indica se a venda possui cliente.</param>
        /// <param name="quantidadeJaCompradaPeloCliente">Quantidade já comprada pelo cliente nesta oferta.</param>
        public decimal CalcularQuantidadePromocional(
            decimal quantidadeSolicitada,
            bool clienteIdentificado,
            decimal quantidadeJaCompradaPeloCliente)
        {
            if (quantidadeSolicitada <= 0)
            {
                return 0m;
            }

            var permitido = quantidadeSolicitada;

            if (QuantidadeRestante is decimal restante)
            {
                permitido = Math.Min(permitido, restante);
            }

            if (LimitePorCliente is decimal limiteCliente)
            {
                if (!clienteIdentificado)
                {
                    return 0m;
                }

                permitido = Math.Min(permitido, Math.Max(0m, limiteCliente - quantidadeJaCompradaPeloCliente));
            }

            return Math.Max(0m, permitido);
        }

        /// <summary>
        /// Altera a oferta. Ofertas canceladas ou encerradas não podem ser editadas.
        /// Depois da primeira venda, o preço e o início ficam bloqueados para preservar o histórico,
        /// e a quantidade limite não pode ficar abaixo do que já foi vendido.
        /// </summary>
        public void Editar(
            string titulo,
            string? descricao,
            decimal precoPromocional,
            decimal precoOriginal,
            DateTime inicioUtc,
            DateTime fimUtc,
            decimal? quantidadeLimite,
            decimal? limitePorCliente,
            DateTime agoraUtc)
        {
            var situacao = ObterSituacao(agoraUtc);

            if (situacao is SituacaoOferta.Cancelada or SituacaoOferta.Encerrada)
            {
                throw new InvalidOperationException("Ofertas canceladas ou encerradas não podem ser alteradas.");
            }

            if (QuantidadeVendida > 0 && (precoPromocional != PrecoPromocional || inicioUtc != InicioUtc))
            {
                throw new InvalidOperationException(
                    "Esta oferta já foi usada em vendas: o preço promocional e o início não podem mudar.");
            }

            if (quantidadeLimite is decimal limite && limite < QuantidadeVendida)
            {
                throw new InvalidOperationException(
                    $"A quantidade limite não pode ser menor que a já vendida ({QuantidadeVendida:0.###}).");
            }

            DefinirTextos(titulo, descricao);

            if (QuantidadeVendida == 0)
            {
                DefinirPreco(precoPromocional, precoOriginal);
            }

            DefinirPeriodo(inicioUtc, fimUtc);
            DefinirLimites(quantidadeLimite, limitePorCliente);
            RegistrarAtualizacao();
        }

        /// <summary>
        /// Cancela a oferta: ela deixa de ser aplicada em novas vendas.
        /// As vendas já registradas mantêm o preço praticado.
        /// </summary>
        public void Cancelar(DateTime agoraUtc)
        {
            var situacao = ObterSituacao(agoraUtc);

            if (situacao == SituacaoOferta.Cancelada)
            {
                throw new InvalidOperationException("A oferta já está cancelada.");
            }

            if (situacao == SituacaoOferta.Encerrada)
            {
                throw new InvalidOperationException("Ofertas encerradas não podem ser canceladas.");
            }

            Cancelada = true;
            DataCancelamento = agoraUtc;
            RegistrarAtualizacao();
        }

        private void DefinirTextos(string titulo, string? descricao)
        {
            Titulo = ValidacaoTexto.Obrigatorio(titulo, TamanhoMaximoTitulo, "O título da oferta", nameof(titulo));
            Descricao = ValidacaoTexto.Opcional(descricao, TamanhoMaximoDescricao, "A descrição", nameof(descricao));
        }

        private void DefinirPreco(decimal precoPromocional, decimal precoOriginal)
        {
            ValidacaoTexto.ValidarValorMonetario(precoPromocional, "O preço promocional", nameof(precoPromocional));

            if (precoPromocional >= precoOriginal)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(precoPromocional),
                    $"O preço promocional deve ser menor que o preço atual do produto (R$ {precoOriginal:0.00}).");
            }

            PrecoPromocional = precoPromocional;
        }

        private void DefinirPeriodo(DateTime inicioUtc, DateTime fimUtc)
        {
            if (fimUtc <= inicioUtc)
            {
                throw new ArgumentException("O encerramento deve ser posterior ao início.", nameof(fimUtc));
            }

            InicioUtc = inicioUtc;
            FimUtc = fimUtc;
        }

        private void DefinirLimites(decimal? quantidadeLimite, decimal? limitePorCliente)
        {
            if (quantidadeLimite is decimal limite)
            {
                ValidacaoTexto.ValidarQuantidade(limite, "A quantidade disponível", nameof(quantidadeLimite));
            }

            if (limitePorCliente is decimal limiteCliente)
            {
                ValidacaoTexto.ValidarQuantidade(limiteCliente, "O limite por cliente", nameof(limitePorCliente));
            }

            QuantidadeLimite = quantidadeLimite;
            LimitePorCliente = limitePorCliente;
        }
    }
}
