using System.Text.RegularExpressions;
using FornoDigitalDomain.Common;
using FornoDigitalDomain.Enums.Cupons;

namespace FornoDigitalDomain.Entities.Cupons
{
    /// <summary>
    /// Cupom de desconto aplicado sobre o subtotal da venda (já com os preços de oferta).
    /// O código é único sem diferenciar maiúsculas: "bemvindo10" e "BEMVINDO10" são o mesmo cupom.
    /// </summary>
    public sealed partial class Cupom : EntityBase
    {
        /// <summary>Tamanho máximo do código.</summary>
        public const int TamanhoMaximoCodigo = 30;

        /// <summary>Tamanho máximo da descrição.</summary>
        public const int TamanhoMaximoDescricao = 150;

        /// <summary>Código normalizado em maiúsculas.</summary>
        public string Codigo { get; private set; } = string.Empty;

        /// <summary>Descrição exibida ao aplicar o cupom.</summary>
        public string Descricao { get; private set; } = string.Empty;

        /// <summary>Forma de cálculo do desconto.</summary>
        public TipoDescontoCupom Tipo { get; private set; }

        /// <summary>Valor em reais (valor fixo) ou percentual de 0,01 a 100 (percentual).</summary>
        public decimal Valor { get; private set; }

        /// <summary>Subtotal mínimo da compra para usar o cupom, opcional.</summary>
        public decimal? ValorMinimoCompra { get; private set; }

        /// <summary>Teto do desconto percentual, opcional.</summary>
        public decimal? DescontoMaximo { get; private set; }

        /// <summary>Início da validade (UTC, inclusivo).</summary>
        public DateTime InicioUtc { get; private set; }

        /// <summary>Fim da validade (UTC, exclusivo).</summary>
        public DateTime FimUtc { get; private set; }

        /// <summary>Quantidade total de utilizações permitidas; vazio para ilimitado.</summary>
        public int? LimiteUtilizacoes { get; private set; }

        /// <summary>Utilizações permitidas por cliente; vazio para ilimitado. Exige cliente identificado.</summary>
        public int? LimitePorCliente { get; private set; }

        /// <summary>Indica se o cupom está habilitado.</summary>
        public bool Ativo { get; private set; }

        /// <summary>
        /// Quantidade de vendas que usaram o cupom.
        /// É incrementada pela infraestrutura de forma atômica, respeitando o limite.
        /// </summary>
        public int QuantidadeUtilizada { get; private set; }

        private Cupom()
        {
        }

        /// <summary>
        /// Cria um cupom ativo.
        /// </summary>
        public Cupom(
            string codigo,
            string descricao,
            TipoDescontoCupom tipo,
            decimal valor,
            decimal? valorMinimoCompra,
            decimal? descontoMaximo,
            DateTime inicioUtc,
            DateTime fimUtc,
            int? limiteUtilizacoes,
            int? limitePorCliente)
        {
            Codigo = NormalizarCodigo(codigo);
            DefinirDesconto(tipo, valor, descontoMaximo);
            DefinirRegras(descricao, valorMinimoCompra, inicioUtc, fimUtc, limiteUtilizacoes, limitePorCliente);
            Ativo = true;
        }

        /// <summary>
        /// Converte o código para o formato gravado: sem espaços externos e em maiúsculas.
        /// Aceita letras sem acento, números, hífen e sublinhado.
        /// </summary>
        /// <exception cref="ArgumentException">Código vazio, longo ou com caracteres inválidos.</exception>
        public static string NormalizarCodigo(string? codigo)
        {
            var texto = ValidacaoTexto.Obrigatorio(codigo, TamanhoMaximoCodigo, "O código do cupom", nameof(codigo))
                .ToUpperInvariant();

            if (!FormatoCodigo().IsMatch(texto))
            {
                throw new ArgumentException(
                    "O código do cupom deve conter apenas letras sem acento, números, hífen e sublinhado.",
                    nameof(codigo));
            }

            return texto;
        }

        /// <summary>
        /// Situação do cupom no momento informado.
        /// </summary>
        public SituacaoCupom ObterSituacao(DateTime agoraUtc) =>
            CalcularSituacao(Ativo, InicioUtc, FimUtc, LimiteUtilizacoes, QuantidadeUtilizada, agoraUtc);

        /// <summary>
        /// Regra da situação do cupom, também usada pelas consultas que projetam os dados sem carregar a entidade.
        /// </summary>
        public static SituacaoCupom CalcularSituacao(
            bool ativo,
            DateTime inicioUtc,
            DateTime fimUtc,
            int? limiteUtilizacoes,
            int quantidadeUtilizada,
            DateTime agoraUtc)
        {
            if (!ativo)
            {
                return SituacaoCupom.Inativo;
            }

            if (agoraUtc < inicioUtc)
            {
                return SituacaoCupom.Agendado;
            }

            if (agoraUtc >= fimUtc)
            {
                return SituacaoCupom.Expirado;
            }

            if (limiteUtilizacoes is int limite && quantidadeUtilizada >= limite)
            {
                return SituacaoCupom.Esgotado;
            }

            return SituacaoCupom.Ativo;
        }

        /// <summary>
        /// Valida o uso do cupom em uma venda. Retorna <c>null</c> quando o uso é permitido,
        /// ou a mensagem que explica por que o cupom não pode ser aplicado.
        /// </summary>
        /// <param name="agoraUtc">Momento da venda.</param>
        /// <param name="subtotal">Subtotal da venda (com preços de oferta).</param>
        /// <param name="clienteIdentificado">Indica se a venda possui cliente.</param>
        /// <param name="utilizacoesDoCliente">Quantas vezes o cliente já usou este cupom.</param>
        public string? ValidarUso(
            DateTime agoraUtc,
            decimal subtotal,
            bool clienteIdentificado,
            int utilizacoesDoCliente)
        {
            switch (ObterSituacao(agoraUtc))
            {
                case SituacaoCupom.Inativo:
                    return "Este cupom está desativado.";
                case SituacaoCupom.Agendado:
                    return "Este cupom ainda não está válido.";
                case SituacaoCupom.Expirado:
                    return "Este cupom expirou.";
                case SituacaoCupom.Esgotado:
                    return "Este cupom atingiu o limite de utilizações.";
            }

            if (ValorMinimoCompra is decimal minimo && subtotal < minimo)
            {
                return $"Este cupom exige compra mínima de R$ {minimo:0.00}.";
            }

            if (LimitePorCliente is int limiteCliente)
            {
                if (!clienteIdentificado)
                {
                    return "Identifique o cliente para usar este cupom.";
                }

                if (utilizacoesDoCliente >= limiteCliente)
                {
                    return "O cliente já atingiu o limite de uso deste cupom.";
                }
            }

            if (CalcularDesconto(subtotal) <= 0)
            {
                return "Este cupom não gera desconto nesta compra.";
            }

            return null;
        }

        /// <summary>
        /// Desconto concedido sobre o subtotal, nunca maior que o próprio subtotal.
        /// Percentual: arredondado para o centavo mais próximo e limitado ao desconto máximo.
        /// </summary>
        public decimal CalcularDesconto(decimal subtotal)
        {
            if (subtotal <= 0)
            {
                return 0m;
            }

            var desconto = Tipo == TipoDescontoCupom.ValorFixo
                ? Valor
                : decimal.Round(subtotal * Valor / 100m, 2, MidpointRounding.AwayFromZero);

            if (DescontoMaximo is decimal maximo)
            {
                desconto = Math.Min(desconto, maximo);
            }

            return Math.Min(desconto, subtotal);
        }

        /// <summary>
        /// Altera o cupom. Depois do primeiro uso, o tipo e o valor do desconto ficam bloqueados
        /// para não mudar o significado das vendas já registradas, e o limite total
        /// não pode ficar abaixo das utilizações já feitas. O código nunca muda.
        /// </summary>
        public void Editar(
            string descricao,
            TipoDescontoCupom tipo,
            decimal valor,
            decimal? valorMinimoCompra,
            decimal? descontoMaximo,
            DateTime inicioUtc,
            DateTime fimUtc,
            int? limiteUtilizacoes,
            int? limitePorCliente)
        {
            if (QuantidadeUtilizada > 0 && (tipo != Tipo || valor != Valor || descontoMaximo != DescontoMaximo))
            {
                throw new InvalidOperationException(
                    "Este cupom já foi usado: o tipo, o valor e o desconto máximo não podem mudar.");
            }

            if (limiteUtilizacoes is int limite && limite < QuantidadeUtilizada)
            {
                throw new InvalidOperationException(
                    $"O limite total não pode ser menor que as utilizações já feitas ({QuantidadeUtilizada}).");
            }

            DefinirDesconto(tipo, valor, descontoMaximo);
            DefinirRegras(descricao, valorMinimoCompra, inicioUtc, fimUtc, limiteUtilizacoes, limitePorCliente);
            RegistrarAtualizacao();
        }

        /// <summary>
        /// Habilita o cupom.
        /// </summary>
        public void Ativar()
        {
            if (Ativo)
            {
                return;
            }

            Ativo = true;
            RegistrarAtualizacao();
        }

        /// <summary>
        /// Desabilita o cupom. As vendas anteriores mantêm o desconto concedido.
        /// </summary>
        public void Desativar()
        {
            if (!Ativo)
            {
                return;
            }

            Ativo = false;
            RegistrarAtualizacao();
        }

        private void DefinirDesconto(TipoDescontoCupom tipo, decimal valor, decimal? descontoMaximo)
        {
            if (!Enum.IsDefined(tipo))
            {
                throw new ArgumentOutOfRangeException(nameof(tipo), "O tipo de desconto não é válido.");
            }

            ValidacaoTexto.ValidarValorMonetario(valor, "O valor do desconto", nameof(valor));

            if (tipo == TipoDescontoCupom.Percentual && valor > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(valor), "O percentual deve estar entre 0,01 e 100.");
            }

            if (descontoMaximo is decimal maximo)
            {
                if (tipo != TipoDescontoCupom.Percentual)
                {
                    throw new ArgumentException(
                        "O desconto máximo só se aplica a cupons percentuais.",
                        nameof(descontoMaximo));
                }

                ValidacaoTexto.ValidarValorMonetario(maximo, "O desconto máximo", nameof(descontoMaximo));
            }

            Tipo = tipo;
            Valor = valor;
            DescontoMaximo = descontoMaximo;
        }

        private void DefinirRegras(
            string descricao,
            decimal? valorMinimoCompra,
            DateTime inicioUtc,
            DateTime fimUtc,
            int? limiteUtilizacoes,
            int? limitePorCliente)
        {
            Descricao = ValidacaoTexto.Obrigatorio(descricao, TamanhoMaximoDescricao, "A descrição do cupom", nameof(descricao));

            if (valorMinimoCompra is decimal minimo)
            {
                ValidacaoTexto.ValidarValorMonetario(minimo, "O valor mínimo da compra", nameof(valorMinimoCompra));
            }

            if (fimUtc <= inicioUtc)
            {
                throw new ArgumentException("O fim da validade deve ser posterior ao início.", nameof(fimUtc));
            }

            if (limiteUtilizacoes is <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(limiteUtilizacoes), "O limite total deve ser maior que zero.");
            }

            if (limitePorCliente is <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(limitePorCliente), "O limite por cliente deve ser maior que zero.");
            }

            ValorMinimoCompra = valorMinimoCompra;
            InicioUtc = inicioUtc;
            FimUtc = fimUtc;
            LimiteUtilizacoes = limiteUtilizacoes;
            LimitePorCliente = limitePorCliente;
        }

        [GeneratedRegex("^[A-Z0-9_-]+$")]
        private static partial Regex FormatoCodigo();
    }
}
