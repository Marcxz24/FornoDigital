using System.ComponentModel.DataAnnotations;
using FornoDigitalDomain.Enums.Entregas;

namespace FornoDigitalApi.Contracts.Entregas
{
    /// <summary>
    /// Endereço e contato da entrega informados no registro da venda.
    /// </summary>
    public sealed class DadosEntregaRequest
    {
        /// <summary>CEP (opcional; somente números ou no formato 00000-000).</summary>
        [StringLength(9)]
        public string? Cep { get; init; }

        /// <summary>Rua.</summary>
        [Required(ErrorMessage = "Informe a rua da entrega.")]
        [StringLength(150)]
        public string Rua { get; init; } = string.Empty;

        /// <summary>Número.</summary>
        [Required(ErrorMessage = "Informe o número do endereço.")]
        [StringLength(20)]
        public string Numero { get; init; } = string.Empty;

        /// <summary>Complemento.</summary>
        [StringLength(100)]
        public string? Complemento { get; init; }

        /// <summary>Bairro.</summary>
        [Required(ErrorMessage = "Informe o bairro da entrega.")]
        [StringLength(100)]
        public string Bairro { get; init; } = string.Empty;

        /// <summary>Cidade.</summary>
        [Required(ErrorMessage = "Informe a cidade da entrega.")]
        [StringLength(100)]
        public string Cidade { get; init; } = string.Empty;

        /// <summary>Ponto de referência.</summary>
        [StringLength(200)]
        public string? Referencia { get; init; }

        /// <summary>Telefone para contato na entrega.</summary>
        [Required(ErrorMessage = "Informe o telefone para contato.")]
        [StringLength(20)]
        public string TelefoneContato { get; init; } = string.Empty;

        /// <summary>Observações para o entregador.</summary>
        [StringLength(500)]
        public string? Observacoes { get; init; }

        /// <summary>Entregador já definido (opcional).</summary>
        public Guid? EntregadorId { get; init; }
    }

    /// <summary>
    /// Mudança de status de uma entrega.
    /// </summary>
    public sealed class AtualizarStatusEntregaRequest
    {
        /// <summary>Novo status: 2 (Em andamento), 3 (Concluída) ou 4 (Cancelada).</summary>
        [EnumDataType(typeof(StatusEntrega), ErrorMessage = "Status inválido.")]
        public StatusEntrega Status { get; init; }

        /// <summary>Motivo, obrigatório no cancelamento.</summary>
        [StringLength(300)]
        public string? Motivo { get; init; }
    }

    /// <summary>
    /// Entregador a atribuir.
    /// </summary>
    public sealed class AtribuirEntregadorRequest
    {
        /// <summary>Entregador.</summary>
        [Required(ErrorMessage = "Selecione o entregador.")]
        public Guid? EntregadorId { get; init; }
    }

    /// <summary>
    /// Dados do entregador.
    /// </summary>
    public sealed class EntregadorRequest
    {
        /// <summary>Nome.</summary>
        [Required(ErrorMessage = "Informe o nome do entregador.")]
        [StringLength(100)]
        public string Nome { get; init; } = string.Empty;

        /// <summary>Telefone.</summary>
        [StringLength(20)]
        public string? Telefone { get; init; }
    }

    /// <summary>
    /// Situação do entregador.
    /// </summary>
    public sealed class AlterarStatusEntregadorRequest
    {
        /// <summary><c>true</c> para ativar, <c>false</c> para desativar.</summary>
        public bool Ativo { get; init; }
    }

    /// <summary>
    /// Dados de um entregador devolvidos pela API.
    /// </summary>
    public sealed record EntregadorResponse(Guid Id, string Nome, string? Telefone, bool Ativo, DateTime DataCadastro);
}
