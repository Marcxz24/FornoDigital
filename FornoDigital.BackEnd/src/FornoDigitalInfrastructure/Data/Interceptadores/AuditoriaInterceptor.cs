using FornoDigitalApplication.Autenticacao;
using FornoDigitalDomain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace FornoDigitalInfrastructure.Data.Interceptadores
{
    /// <summary>
    /// Registra automaticamente qual funcionário criou ou alterou cada registro,
    /// preenchendo <see cref="EntityBase.CriadoPorFuncionarioId"/> e
    /// <see cref="EntityBase.AtualizadoPorFuncionarioId"/> antes de salvar.
    /// Assim nenhum caso de uso precisa repetir essa lógica.
    /// </summary>
    public sealed class AuditoriaInterceptor : SaveChangesInterceptor
    {
        private readonly IUsuarioAtual _usuarioAtual;

        /// <summary>
        /// Inicializa o interceptador com o acesso ao usuário autenticado.
        /// </summary>
        public AuditoriaInterceptor(IUsuarioAtual usuarioAtual)
        {
            _usuarioAtual = usuarioAtual;
        }

        /// <inheritdoc />
        public override InterceptionResult<int> SavingChanges(
            DbContextEventData eventData,
            InterceptionResult<int> result)
        {
            RegistrarAutoria(eventData.Context);

            return base.SavingChanges(eventData, result);
        }

        /// <inheritdoc />
        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            RegistrarAutoria(eventData.Context);

            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        /// <summary>
        /// Preenche a autoria das entidades adicionadas ou modificadas.
        /// Sem usuário autenticado (por exemplo, na criação do administrador inicial) nada é preenchido.
        /// </summary>
        private void RegistrarAutoria(DbContext? context)
        {
            var funcionarioId = _usuarioAtual.FuncionarioId;

            if (context is null || funcionarioId is null)
            {
                return;
            }

            foreach (var entrada in context.ChangeTracker.Entries<EntityBase>())
            {
                if (entrada.State == EntityState.Added)
                {
                    DefinirSeMapeado(entrada, nameof(EntityBase.CriadoPorFuncionarioId), funcionarioId.Value);
                }
                else if (entrada.State == EntityState.Modified)
                {
                    DefinirSeMapeado(entrada, nameof(EntityBase.AtualizadoPorFuncionarioId), funcionarioId.Value);
                }
            }
        }

        /// <summary>
        /// Atribui o valor somente quando a coluna existe para a entidade
        /// (por exemplo, itens de venda não guardam autoria própria).
        /// </summary>
        private static void DefinirSeMapeado(
            EntityEntry<EntityBase> entrada,
            string propriedade,
            Guid funcionarioId)
        {
            if (entrada.Metadata.FindProperty(propriedade) is null)
            {
                return;
            }

            entrada.Property<Guid?>(propriedade).CurrentValue = funcionarioId;
        }
    }
}