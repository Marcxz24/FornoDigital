using FornoDigitalDomain.Common;

namespace FornoDigitalDomain.Entities.Funcionarios
{
    /// <summary>
    /// Representa uma pessoa que trabalha na padaria.
    /// Os dados de acesso (login, senha e funções) ficam no ASP.NET Core Identity
    /// e são vinculados ao funcionário pelo identificador; esta entidade não guarda senhas.
    /// </summary>
    public sealed class Funcionario : EntityBase
    {
        /// <summary>Quantidade máxima de caracteres do nome.</summary>
        public const int TamanhoMaximoNome = 150;

        /// <summary>Quantidade máxima de caracteres do telefone.</summary>
        public const int TamanhoMaximoTelefone = 20;

        /// <summary>Quantidade máxima de caracteres do e-mail.</summary>
        public const int TamanhoMaximoEmail = 254;

        /// <summary>Quantidade máxima de caracteres do cargo.</summary>
        public const int TamanhoMaximoCargo = 80;

        /// <summary>
        /// Nome completo do funcionário. Obrigatório.
        /// </summary>
        public string Nome { get; private set; } = string.Empty;

        /// <summary>
        /// CPF com 11 dígitos, sem pontuação. Opcional, mas único quando informado.
        /// </summary>
        public string? Cpf { get; private set; }

        /// <summary>
        /// Telefone de contato. Opcional.
        /// </summary>
        public string? Telefone { get; private set; }

        /// <summary>
        /// E-mail de contato, armazenado em minúsculas. Opcional.
        /// </summary>
        public string? Email { get; private set; }

        /// <summary>
        /// Cargo descritivo (por exemplo, "Padeiro" ou "Atendente"). Opcional.
        /// Não define permissões: as permissões vêm das funções da conta de acesso.
        /// </summary>
        public string? Cargo { get; private set; }

        /// <summary>
        /// Data de contratação. Opcional e nunca no futuro.
        /// </summary>
        public DateOnly? DataContratacao { get; private set; }

        /// <summary>
        /// Indica se o funcionário está ativo. Funcionários inativos não conseguem entrar no sistema.
        /// Funcionários não são excluídos para preservar o histórico de quem realizou cada operação.
        /// </summary>
        public bool Ativo { get; private set; }

        /// <summary>
        /// Construtor usado pelo Entity Framework Core para materializar o registro.
        /// </summary>
        private Funcionario()
        {
        }

        /// <summary>
        /// Cria um funcionário ativo com os dados informados.
        /// </summary>
        /// <exception cref="ArgumentException">Lançada quando algum dado é inválido.</exception>
        public Funcionario(
            string nome,
            string? cpf,
            string? telefone,
            string? email,
            string? cargo,
            DateOnly? dataContratacao)
        {
            DefinirDados(nome, cpf, telefone, email, cargo, dataContratacao);
            Ativo = true;
        }

        /// <summary>
        /// Substitui os dados cadastrais do funcionário e registra a data da atualização.
        /// Dados opcionais enviados vazios são removidos.
        /// </summary>
        /// <exception cref="ArgumentException">Lançada quando algum dado é inválido.</exception>
        public void AtualizarDados(
            string nome,
            string? cpf,
            string? telefone,
            string? email,
            string? cargo,
            DateOnly? dataContratacao)
        {
            DefinirDados(nome, cpf, telefone, email, cargo, dataContratacao);
            RegistrarAtualizacao();
        }

        /// <summary>
        /// Reativa o funcionário. Não faz nada se ele já estiver ativo.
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
        /// Desativa o funcionário, impedindo novos acessos. Não faz nada se ele já estiver inativo.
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

        /// <summary>
        /// Valida e normaliza os dados cadastrais antes de atribuí-los.
        /// Nada é alterado quando algum dado é inválido.
        /// </summary>
        private void DefinirDados(
            string nome,
            string? cpf,
            string? telefone,
            string? email,
            string? cargo,
            DateOnly? dataContratacao)
        {
            if (string.IsNullOrWhiteSpace(nome))
            {
                throw new ArgumentException("O nome do funcionário é obrigatório.", nameof(nome));
            }

            var nomeNormalizado = nome.Trim();

            if (nomeNormalizado.Length > TamanhoMaximoNome)
            {
                throw new ArgumentException(
                    $"O nome deve ter no máximo {TamanhoMaximoNome} caracteres.",
                    nameof(nome));
            }

            var cpfNormalizado = NormalizarCpf(cpf);
            var telefoneNormalizado = NormalizarOpcional(telefone);

            if (telefoneNormalizado?.Length > TamanhoMaximoTelefone)
            {
                throw new ArgumentException(
                    $"O telefone deve ter no máximo {TamanhoMaximoTelefone} caracteres.",
                    nameof(telefone));
            }

            var emailNormalizado = NormalizarOpcional(email)?.ToLowerInvariant();

            if (emailNormalizado is not null &&
                (emailNormalizado.Length > TamanhoMaximoEmail || !emailNormalizado.Contains('@')))
            {
                throw new ArgumentException("O e-mail informado não é válido.", nameof(email));
            }

            var cargoNormalizado = NormalizarOpcional(cargo);

            if (cargoNormalizado?.Length > TamanhoMaximoCargo)
            {
                throw new ArgumentException(
                    $"O cargo deve ter no máximo {TamanhoMaximoCargo} caracteres.",
                    nameof(cargo));
            }

            if (dataContratacao > DateOnly.FromDateTime(DateTime.Today))
            {
                throw new ArgumentException(
                    "A data de contratação não pode estar no futuro.",
                    nameof(dataContratacao));
            }

            Nome = nomeNormalizado;
            Cpf = cpfNormalizado;
            Telefone = telefoneNormalizado;
            Email = emailNormalizado;
            Cargo = cargoNormalizado;
            DataContratacao = dataContratacao;
        }

        /// <summary>
        /// Remove espaços externos e retorna <c>null</c> quando o valor estiver vazio.
        /// </summary>
        private static string? NormalizarOpcional(string? valor) =>
            string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();

        /// <summary>
        /// Mantém somente os dígitos do CPF e confere os dígitos verificadores.
        /// Retorna <c>null</c> quando o CPF não foi informado.
        /// </summary>
        /// <exception cref="ArgumentException">Lançada quando o CPF informado não é válido.</exception>
        private static string? NormalizarCpf(string? cpf)
        {
            if (string.IsNullOrWhiteSpace(cpf))
            {
                return null;
            }

            var digitos = new string(cpf.Where(char.IsAsciiDigit).ToArray());

            if (!CpfValido(digitos))
            {
                throw new ArgumentException("O CPF informado não é válido.", nameof(cpf));
            }

            return digitos;
        }

        /// <summary>
        /// Confere se o CPF possui 11 dígitos, não é uma sequência repetida
        /// e se os dois dígitos verificadores estão corretos.
        /// </summary>
        private static bool CpfValido(string cpf)
        {
            if (cpf.Length != 11 || cpf.Distinct().Count() == 1)
            {
                return false;
            }

            return CalcularDigitoVerificador(cpf, 9) == cpf[9] - '0' &&
                   CalcularDigitoVerificador(cpf, 10) == cpf[10] - '0';
        }

        /// <summary>
        /// Calcula um dígito verificador do CPF a partir dos primeiros dígitos informados.
        /// </summary>
        /// <param name="cpf">CPF somente com dígitos.</param>
        /// <param name="quantidadeDigitos">9 para o primeiro dígito verificador; 10 para o segundo.</param>
        private static int CalcularDigitoVerificador(string cpf, int quantidadeDigitos)
        {
            var soma = 0;

            for (var indice = 0; indice < quantidadeDigitos; indice++)
            {
                soma += (cpf[indice] - '0') * (quantidadeDigitos + 1 - indice);
            }

            var resto = soma % 11;

            return resto < 2 ? 0 : 11 - resto;
        }
    }
}