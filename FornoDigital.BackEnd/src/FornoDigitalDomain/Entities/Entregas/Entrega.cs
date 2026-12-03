using FornoDigitalDomain.Common;
using FornoDigitalDomain.Enums.Entregas;

namespace FornoDigitalDomain.Entities.Entregas
{
    /// <summary>
    /// Entrega de uma venda no endereço informado pelo cliente.
    /// O endereço é uma cópia própria, preservada mesmo que o cadastro do cliente mude depois.
    /// Cada venda possui no máximo uma entrega.
    /// </summary>
    public sealed class Entrega : EntityBase
    {
        /// <summary>Tamanho máximo da rua.</summary>
        public const int TamanhoMaximoRua = 150;

        /// <summary>Tamanho máximo do número.</summary>
        public const int TamanhoMaximoNumero = 20;

        /// <summary>Tamanho máximo do complemento.</summary>
        public const int TamanhoMaximoComplemento = 100;

        /// <summary>Tamanho máximo do bairro.</summary>
        public const int TamanhoMaximoBairro = 100;

        /// <summary>Tamanho máximo da cidade.</summary>
        public const int TamanhoMaximoCidade = 100;

        /// <summary>Tamanho máximo da referência.</summary>
        public const int TamanhoMaximoReferencia = 200;

        /// <summary>Tamanho máximo do telefone.</summary>
        public const int TamanhoMaximoTelefone = 20;

        /// <summary>Tamanho máximo das observações.</summary>
        public const int TamanhoMaximoObservacoes = 500;

        /// <summary>Tamanho máximo do motivo de cancelamento.</summary>
        public const int TamanhoMaximoMotivo = 300;

        /// <summary>Venda entregue.</summary>
        public Guid VendaId { get; private set; }

        /// <summary>Entregador responsável, quando já definido.</summary>
        public Guid? EntregadorId { get; private set; }

        /// <summary>Andamento da entrega.</summary>
        public StatusEntrega Status { get; private set; }

        /// <summary>CEP com 8 dígitos, opcional.</summary>
        public string? Cep { get; private set; }

        /// <summary>Rua ou logradouro.</summary>
        public string Rua { get; private set; } = string.Empty;

        /// <summary>Número do endereço (aceita "S/N").</summary>
        public string Numero { get; private set; } = string.Empty;

        /// <summary>Complemento, opcional.</summary>
        public string? Complemento { get; private set; }

        /// <summary>Bairro como foi digitado.</summary>
        public string Bairro { get; private set; } = string.Empty;

        /// <summary>
        /// Bairro sem acentos, espaços repetidos e diferenças de maiúsculas.
        /// Usado para filtrar e agrupar ("Centro", "centro" e "CENTRO" são o mesmo bairro).
        /// </summary>
        public string BairroNormalizado { get; private set; } = string.Empty;

        /// <summary>Cidade.</summary>
        public string Cidade { get; private set; } = string.Empty;

        /// <summary>Ponto de referência, opcional.</summary>
        public string? Referencia { get; private set; }

        /// <summary>Telefone para contato na entrega.</summary>
        public string TelefoneContato { get; private set; } = string.Empty;

        /// <summary>Observações para o entregador, opcional.</summary>
        public string? Observacoes { get; private set; }

        /// <summary>Data e hora UTC em que a entrega saiu.</summary>
        public DateTime? DataInicio { get; private set; }

        /// <summary>Data e hora UTC em que a entrega foi concluída.</summary>
        public DateTime? DataConclusao { get; private set; }

        /// <summary>Data e hora UTC do cancelamento.</summary>
        public DateTime? DataCancelamento { get; private set; }

        /// <summary>Motivo informado no cancelamento.</summary>
        public string? MotivoCancelamento { get; private set; }

        private Entrega()
        {
        }

        /// <summary>
        /// Cria uma entrega pendente para a venda.
        /// </summary>
        /// <exception cref="ArgumentException">Endereço ou contato inválido.</exception>
        public Entrega(
            Guid vendaId,
            string? cep,
            string rua,
            string numero,
            string? complemento,
            string bairro,
            string cidade,
            string? referencia,
            string telefoneContato,
            string? observacoes,
            Guid? entregadorId = null)
        {
            if (vendaId == Guid.Empty)
            {
                throw new ArgumentException("A venda da entrega é obrigatória.", nameof(vendaId));
            }

            if (entregadorId == Guid.Empty)
            {
                throw new ArgumentException("O entregador informado não é válido.", nameof(entregadorId));
            }

            VendaId = vendaId;
            EntregadorId = entregadorId;
            Status = StatusEntrega.Pendente;
            Cep = NormalizarCep(cep);
            Rua = ValidacaoTexto.Obrigatorio(rua, TamanhoMaximoRua, "A rua", nameof(rua));
            Numero = ValidacaoTexto.Obrigatorio(numero, TamanhoMaximoNumero, "O número", nameof(numero));
            Complemento = ValidacaoTexto.Opcional(complemento, TamanhoMaximoComplemento, "O complemento", nameof(complemento));
            Bairro = ValidacaoTexto.Obrigatorio(bairro, TamanhoMaximoBairro, "O bairro", nameof(bairro));
            BairroNormalizado = NormalizadorTexto.NormalizarChave(Bairro);
            Cidade = ValidacaoTexto.Obrigatorio(cidade, TamanhoMaximoCidade, "A cidade", nameof(cidade));
            Referencia = ValidacaoTexto.Opcional(referencia, TamanhoMaximoReferencia, "A referência", nameof(referencia));
            TelefoneContato = ValidacaoTexto.Obrigatorio(
                telefoneContato,
                TamanhoMaximoTelefone,
                "O telefone para contato",
                nameof(telefoneContato));
            Observacoes = ValidacaoTexto.Opcional(observacoes, TamanhoMaximoObservacoes, "As observações", nameof(observacoes));
        }

        /// <summary>
        /// Define ou troca o entregador enquanto a entrega não terminou.
        /// </summary>
        /// <exception cref="InvalidOperationException">Entrega concluída ou cancelada.</exception>
        public void AtribuirEntregador(Guid entregadorId)
        {
            if (entregadorId == Guid.Empty)
            {
                throw new ArgumentException("O entregador informado não é válido.", nameof(entregadorId));
            }

            GarantirEmAberto("trocar o entregador");

            EntregadorId = entregadorId;
            RegistrarAtualizacao();
        }

        /// <summary>
        /// Marca a saída para entrega. Exige entregador definido e status Pendente.
        /// </summary>
        public void Iniciar(DateTime agoraUtc)
        {
            if (Status != StatusEntrega.Pendente)
            {
                throw new InvalidOperationException("Somente entregas pendentes podem ser iniciadas.");
            }

            if (EntregadorId is null)
            {
                throw new InvalidOperationException("Defina o entregador antes de iniciar a entrega.");
            }

            Status = StatusEntrega.EmAndamento;
            DataInicio = agoraUtc;
            RegistrarAtualizacao();
        }

        /// <summary>
        /// Marca o pedido como entregue. Exige status EmAndamento.
        /// </summary>
        public void Concluir(DateTime agoraUtc)
        {
            if (Status != StatusEntrega.EmAndamento)
            {
                throw new InvalidOperationException("Somente entregas em andamento podem ser concluídas.");
            }

            Status = StatusEntrega.Concluida;
            DataConclusao = agoraUtc;
            RegistrarAtualizacao();
        }

        /// <summary>
        /// Cancela uma entrega pendente ou em andamento, registrando o motivo.
        /// A venda continua registrada; o cancelamento da venda é uma operação separada.
        /// </summary>
        public void Cancelar(string motivo, DateTime agoraUtc)
        {
            GarantirEmAberto("cancelar a entrega");

            MotivoCancelamento = ValidacaoTexto.Obrigatorio(
                motivo,
                TamanhoMaximoMotivo,
                "O motivo do cancelamento",
                nameof(motivo));
            Status = StatusEntrega.Cancelada;
            DataCancelamento = agoraUtc;
            RegistrarAtualizacao();
        }

        private void GarantirEmAberto(string acao)
        {
            if (Status is StatusEntrega.Concluida or StatusEntrega.Cancelada)
            {
                throw new InvalidOperationException(
                    $"Não é possível {acao}: a entrega já foi {(Status == StatusEntrega.Concluida ? "concluída" : "cancelada")}.");
            }
        }

        /// <summary>
        /// Mantém apenas os dígitos do CEP; quando informado, exige 8 dígitos.
        /// </summary>
        private static string? NormalizarCep(string? cep)
        {
            if (string.IsNullOrWhiteSpace(cep))
            {
                return null;
            }

            var digitos = new string(cep.Where(char.IsAsciiDigit).ToArray());

            if (digitos.Length != 8)
            {
                throw new ArgumentException("O CEP deve ter 8 dígitos.", nameof(cep));
            }

            return digitos;
        }
    }
}
