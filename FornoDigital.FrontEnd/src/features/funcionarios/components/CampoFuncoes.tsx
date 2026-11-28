import {
  FUNCOES_ACESSO,
  type FuncaoAcesso,
} from "../../autenticacao/types/autenticacao";
import { DESCRICAO_FUNCOES } from "../utils/funcoes";

interface CampoFuncoesProps {
  idBase: string;
  selecionadas: FuncaoAcesso[];
  onChange: (funcoes: FuncaoAcesso[]) => void;
  erro?: string;
  desabilitado?: boolean;
  /** Funções que não podem ser desmarcadas (por exemplo, a própria função de Administrador). */
  bloqueadas?: FuncaoAcesso[];
}

/**
 * Grupo de caixas de seleção com as funções de acesso e o resumo de cada uma.
 * As funções são mantidas sempre na ordem oficial.
 */
export function CampoFuncoes({
  idBase,
  selecionadas,
  onChange,
  erro,
  desabilitado = false,
  bloqueadas = [],
}: CampoFuncoesProps) {
  const idErro = `${idBase}-error`;

  /**
   * Marca ou desmarca a função mantendo a ordem oficial.
   */
  function alternar(funcao: FuncaoAcesso, marcada: boolean) {
    onChange(
      FUNCOES_ACESSO.filter((item) =>
        item === funcao ? marcada : selecionadas.includes(item),
      ),
    );
  }

  return (
    <fieldset
      className="employee-roles"
      aria-describedby={erro ? idErro : undefined}
      aria-invalid={Boolean(erro)}
    >
      <legend>
        Funções de acesso <span aria-hidden="true">*</span>
      </legend>

      <div className="employee-roles-grid">
        {FUNCOES_ACESSO.map((funcao) => {
          const id = `${idBase}-${funcao.toLowerCase()}`;
          const bloqueada = bloqueadas.includes(funcao);

          return (
            <label className="employee-role-option" htmlFor={id} key={funcao}>
              <input
                id={id}
                type="checkbox"
                checked={selecionadas.includes(funcao)}
                disabled={desabilitado || bloqueada}
                onChange={(event) => alternar(funcao, event.target.checked)}
              />
              <span className="employee-role-text">
                <strong>{funcao}</strong>
                <small>{DESCRICAO_FUNCOES[funcao]}</small>
              </span>
            </label>
          );
        })}
      </div>

      {erro && (
        <span className="client-field-error" id={idErro} role="alert">
          {erro}
        </span>
      )}
    </fieldset>
  );
}
