import { useState } from "react";
import { CampoSenha } from "../../autenticacao/components/CampoSenha";
import { RequisitosSenha } from "../../autenticacao/components/RequisitosSenha";
import { gerarSenhaTemporaria } from "../../autenticacao/utils/politicaSenha";
import type {
  ErrosContaAcesso,
  ValoresContaAcesso,
} from "../utils/contaAcesso";
import { CampoFuncoes } from "./CampoFuncoes";

interface CamposContaAcessoProps {
  idBase: string;
  valores: ValoresContaAcesso;
  erros: ErrosContaAcesso;
  desabilitado?: boolean;
  onChange: (valores: Partial<ValoresContaAcesso>) => void;
}

/**
 * Campos de criação da conta de acesso: login, senha temporária e funções.
 * A senha temporária deve ser repassada ao funcionário, que precisará trocá-la no primeiro acesso.
 */
export function CamposContaAcesso({
  idBase,
  valores,
  erros,
  desabilitado = false,
  onChange,
}: CamposContaAcessoProps) {
  const [senhaGerada, setSenhaGerada] = useState<string | null>(null);

  /**
   * Preenche a senha e a confirmação com uma senha aleatória que atende à política.
   */
  function gerarSenha() {
    const senha = gerarSenhaTemporaria();
    setSenhaGerada(senha);
    onChange({ senha, confirmacao: senha });
  }

  return (
    <div className="employee-account-fields">
      <div className="client-form-grid">
        <label className="client-form-field" htmlFor={`${idBase}-login`}>
          Login <span aria-hidden="true">*</span>
          <input
            id={`${idBase}-login`}
            type="text"
            autoComplete="off"
            autoCapitalize="none"
            spellCheck={false}
            maxLength={50}
            placeholder="ex.: ana.souza"
            value={valores.login}
            disabled={desabilitado}
            onChange={(event) => onChange({ login: event.target.value })}
            aria-invalid={Boolean(erros.login)}
            aria-describedby={erros.login ? `${idBase}-login-error` : undefined}
          />
          {erros.login && (
            <span className="client-field-error" id={`${idBase}-login-error`} role="alert">
              {erros.login}
            </span>
          )}
        </label>

        <div className="employee-password-generator">
          <p className="client-form-intro">
            Repasse a senha temporária ao funcionário: a troca será exigida no primeiro acesso.
          </p>
          <button
            className="client-secondary-button"
            type="button"
            onClick={gerarSenha}
            disabled={desabilitado}
          >
            Gerar senha temporária
          </button>

          {senhaGerada !== null && senhaGerada === valores.senha && (
            <output className="employee-generated-password" htmlFor={`${idBase}-senha`}>
              Senha gerada: <strong>{senhaGerada}</strong>
            </output>
          )}
        </div>

        <CampoSenha
          id={`${idBase}-senha`}
          rotulo="Senha temporária"
          valor={valores.senha}
          onChange={(senha) => onChange({ senha })}
          autoComplete="new-password"
          erro={erros.senha}
          desabilitado={desabilitado}
        />

        <CampoSenha
          id={`${idBase}-confirmacao`}
          rotulo="Confirmar senha"
          valor={valores.confirmacao}
          onChange={(confirmacao) => onChange({ confirmacao })}
          autoComplete="new-password"
          erro={erros.confirmacao}
          desabilitado={desabilitado}
        />
      </div>

      <RequisitosSenha senha={valores.senha} />

      <CampoFuncoes
        idBase={`${idBase}-funcoes`}
        selecionadas={valores.funcoes}
        onChange={(funcoes) => onChange({ funcoes })}
        erro={erros.funcoes}
        desabilitado={desabilitado}
      />
    </div>
  );
}
