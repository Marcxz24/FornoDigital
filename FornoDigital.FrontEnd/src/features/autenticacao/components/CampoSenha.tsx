import { useState } from "react";

interface CampoSenhaProps {
  id: string;
  rotulo: string;
  valor: string;
  onChange: (valor: string) => void;
  /** "current-password" para senhas existentes; "new-password" para senhas novas. */
  autoComplete: "current-password" | "new-password";
  erro?: string;
  obrigatorio?: boolean;
  desabilitado?: boolean;
  autoFocus?: boolean;
}

/**
 * Campo de senha com botão para mostrar ou ocultar o texto digitado.
 * Usa as mesmas classes dos formulários do sistema.
 */
export function CampoSenha({
  id,
  rotulo,
  valor,
  onChange,
  autoComplete,
  erro,
  obrigatorio = true,
  desabilitado = false,
  autoFocus = false,
}: CampoSenhaProps) {
  const [visivel, setVisivel] = useState(false);
  const idErro = `${id}-error`;

  return (
    <label className="client-form-field" htmlFor={id}>
      {rotulo} {obrigatorio && <span aria-hidden="true">*</span>}
      <span className="auth-password-input">
        <input
          id={id}
          type={visivel ? "text" : "password"}
          value={valor}
          autoComplete={autoComplete}
          maxLength={128}
          required={obrigatorio}
          disabled={desabilitado}
          autoFocus={autoFocus}
          onChange={(event) => onChange(event.target.value)}
          aria-invalid={Boolean(erro)}
          aria-describedby={erro ? idErro : undefined}
        />

        <button
          className="auth-password-toggle"
          type="button"
          onClick={() => setVisivel((atual) => !atual)}
          aria-label={
            visivel
              ? `Ocultar ${rotulo.toLocaleLowerCase("pt-BR")}`
              : `Mostrar ${rotulo.toLocaleLowerCase("pt-BR")}`
          }
          aria-pressed={visivel}
          disabled={desabilitado}
        >
          {visivel ? "Ocultar" : "Mostrar"}
        </button>
      </span>
      {erro && (
        <span className="client-field-error" id={idErro} role="alert">
          {erro}
        </span>
      )}
    </label>
  );
}
