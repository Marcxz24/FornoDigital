using FornoDigitalDomain.Common;

namespace FornoDigitalDomain.Entities.Entregas
{
    /// <summary>
    /// Pessoa responsável por levar os pedidos aos clientes.
    /// Não precisa ter conta de acesso ao sistema: é identificada pelo nome e pelo telefone.
    /// Entregadores não são excluídos, para preservar o histórico das entregas.
    /// </summary>
    public sealed class Entregador : EntityBase
    {
        /// <summary>Quantidade máxima de caracteres do nome.</summary>
        public const int TamanhoMaximoNome = 100;

        /// <summary>Quantidade máxima de caracteres do telefone.</summary>
        public const int TamanhoMaximoTelefone = 20;

        /// <summary>Nome do entregador.</summary>
        public string Nome { get; private set; } = string.Empty;

        /// <summary>Telefone de contato, opcional.</summary>
        public string? Telefone { get; private set; }

        /// <summary>Indica se o entregador pode receber novas entregas.</summary>
        public bool Ativo { get; private set; }

        private Entregador()
        {
        }

        /// <summary>
        /// Cria um entregador ativo.
        /// </summary>
        public Entregador(string nome, string? telefone)
        {
            DefinirDados(nome, telefone);
            Ativo = true;
        }

        /// <summary>
        /// Atualiza o nome e o telefone.
        /// </summary>
        public void AtualizarDados(string nome, string? telefone)
        {
            DefinirDados(nome, telefone);
            RegistrarAtualizacao();
        }

        /// <summary>
        /// Permite que o entregador volte a receber entregas.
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
        /// Impede que o entregador receba novas entregas. As entregas anteriores não mudam.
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

        private void DefinirDados(string nome, string? telefone)
        {
            Nome = ValidacaoTexto.Obrigatorio(nome, TamanhoMaximoNome, "O nome do entregador", nameof(nome));
            Telefone = ValidacaoTexto.Opcional(telefone, TamanhoMaximoTelefone, "O telefone", nameof(telefone));
        }
    }
}
