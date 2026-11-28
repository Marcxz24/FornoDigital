using Microsoft.AspNetCore.Identity;

namespace FornoDigitalInfrastructure.Identidade
{
    /// <summary>
    /// Traduz para o português as mensagens de erro do ASP.NET Core Identity
    /// exibidas na interface (política de senha, login repetido etc.).
    /// </summary>
    public sealed class DescritorErrosIdentidade : IdentityErrorDescriber
    {
        /// <inheritdoc />
        public override IdentityError DefaultError() =>
            Criar(nameof(DefaultError), "Não foi possível concluir a operação.");

        /// <inheritdoc />
        public override IdentityError PasswordMismatch() =>
            Criar(nameof(PasswordMismatch), "A senha atual está incorreta.");

        /// <inheritdoc />
        public override IdentityError InvalidToken() =>
            Criar(nameof(InvalidToken), "O token informado é inválido ou expirou.");

        /// <inheritdoc />
        public override IdentityError InvalidUserName(string? userName) =>
            Criar(nameof(InvalidUserName),
                "O login deve conter apenas letras sem acento, números e os caracteres - . _ @ +");

        /// <inheritdoc />
        public override IdentityError DuplicateUserName(string userName) =>
            Criar(nameof(DuplicateUserName), "Este login já está em uso.");

        /// <inheritdoc />
        public override IdentityError PasswordTooShort(int length) =>
            Criar(nameof(PasswordTooShort), $"A senha deve ter pelo menos {length} caracteres.");

        /// <inheritdoc />
        public override IdentityError PasswordRequiresUniqueChars(int uniqueChars) =>
            Criar(nameof(PasswordRequiresUniqueChars),
                $"A senha deve ter pelo menos {uniqueChars} caracteres diferentes.");

        /// <inheritdoc />
        public override IdentityError PasswordRequiresNonAlphanumeric() =>
            Criar(nameof(PasswordRequiresNonAlphanumeric), "A senha deve ter pelo menos um símbolo.");

        /// <inheritdoc />
        public override IdentityError PasswordRequiresDigit() =>
            Criar(nameof(PasswordRequiresDigit), "A senha deve ter pelo menos um número.");

        /// <inheritdoc />
        public override IdentityError PasswordRequiresLower() =>
            Criar(nameof(PasswordRequiresLower), "A senha deve ter pelo menos uma letra minúscula.");

        /// <inheritdoc />
        public override IdentityError PasswordRequiresUpper() =>
            Criar(nameof(PasswordRequiresUpper), "A senha deve ter pelo menos uma letra maiúscula.");

        /// <inheritdoc />
        public override IdentityError UserAlreadyInRole(string role) =>
            Criar(nameof(UserAlreadyInRole), $"A conta já possui a função {role}.");

        /// <inheritdoc />
        public override IdentityError UserNotInRole(string role) =>
            Criar(nameof(UserNotInRole), $"A conta não possui a função {role}.");

        /// <summary>
        /// Monta o erro mantendo o código original do Identity.
        /// </summary>
        private static IdentityError Criar(string codigo, string descricao) =>
            new() { Code = codigo, Description = descricao };
    }
}