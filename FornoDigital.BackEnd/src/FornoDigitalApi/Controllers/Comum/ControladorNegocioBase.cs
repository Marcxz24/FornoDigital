using Microsoft.AspNetCore.Mvc;

namespace FornoDigitalApi.Controllers.Comum
{
    /// <summary>
    /// Base dos controllers de entregas, fidelidade, ofertas e cupons.
    /// Converte as exceções dos casos de uso nas mesmas respostas HTTP usadas no restante da API.
    /// </summary>
    public abstract class ControladorNegocioBase : ControllerBase
    {
        /// <summary>
        /// Indica se a exceção representa uma regra de negócio (e não uma falha inesperada).
        /// </summary>
        protected static bool EhErroDeNegocio(Exception exception) =>
            exception is ArgumentException or InvalidOperationException or KeyNotFoundException;

        /// <summary>
        /// Converte a exceção em 400 (dados inválidos), 404 (não encontrado) ou 409 (operação não permitida).
        /// </summary>
        protected ActionResult TraduzirErro(Exception exception) => exception switch
        {
            KeyNotFoundException => NotFound(new ProblemDetails
            {
                Title = "Registro não encontrado.",
                Detail = exception.Message,
                Status = StatusCodes.Status404NotFound
            }),
            InvalidOperationException => Conflict(new ProblemDetails
            {
                Title = "Operação não permitida.",
                Detail = exception.Message,
                Status = StatusCodes.Status409Conflict
            }),
            ArgumentException argumentException => RespostaValidacao(argumentException),
            _ => StatusCode(StatusCodes.Status500InternalServerError)
        };

        /// <summary>
        /// Devolve um erro de validação (400) com a mensagem da exceção, sem o sufixo técnico do parâmetro.
        /// </summary>
        protected ActionResult RespostaValidacao(ArgumentException exception)
        {
            var mensagem = exception.ParamName is null
                ? exception.Message
                : exception.Message.Replace($" (Parameter '{exception.ParamName}')", string.Empty);

            ModelState.AddModelError(exception.ParamName ?? "dados", mensagem);

            return ValidationProblem(ModelState);
        }

        /// <summary>
        /// Garante que a data recebida esteja em UTC. Datas sem fuso são tratadas como UTC.
        /// </summary>
        protected static DateTime ParaUtc(DateTime data) => data.Kind switch
        {
            DateTimeKind.Utc => data,
            DateTimeKind.Local => data.ToUniversalTime(),
            _ => DateTime.SpecifyKind(data, DateTimeKind.Utc)
        };

        /// <summary>
        /// Versão de <see cref="ParaUtc(DateTime)"/> para datas opcionais.
        /// </summary>
        protected static DateTime? ParaUtc(DateTime? data) => data is DateTime valor ? ParaUtc(valor) : null;
    }
}
