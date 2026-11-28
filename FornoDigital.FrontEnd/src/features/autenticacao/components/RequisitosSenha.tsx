import { REGRAS_SENHA } from "../utils/politicaSenha";

interface RequisitosSenhaProps {
  senha: string;
}

/**
 * Mostra as regras da política de senha e quais já foram atendidas.
 */
export function RequisitosSenha({ senha }: RequisitosSenhaProps) {
  return (
    <ul className="auth-password-rules" aria-label="Requisitos da senha">
      {REGRAS_SENHA.map((regra) => {
        const atendida = regra.atende(senha);

        return (
          <li
            key={regra.descricao}
            className={atendida ? "auth-password-rule-ok" : undefined}
          >
            <span aria-hidden="true">{atendida ? "✓" : "•"}</span>
            {regra.descricao}
            <span className="sr-only">{atendida ? " (atendido)" : " (pendente)"}</span>
          </li>
        );
      })}
    </ul>
  );
}
