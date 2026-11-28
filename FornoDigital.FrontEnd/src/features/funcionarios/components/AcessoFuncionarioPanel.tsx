import { useState, type FormEvent } from "react";
import { CampoSenha } from "../../autenticacao/components/CampoSenha";
import { RequisitosSenha } from "../../autenticacao/components/RequisitosSenha";
import type { FuncaoAcesso } from "../../autenticacao/types/autenticacao";
import {
  gerarSenhaTemporaria,
  senhaAtendePolitica,
} from "../../autenticacao/utils/politicaSenha";
import type { ContaAcessoRequest, Funcionario } from "../types/funcionario";
import {
  CONTA_ACESSO_VAZIA,
  criarContaAcessoRequest,
  validarContaAcesso,
  type ErrosContaAcesso,
  type ValoresContaAcesso,
} from "../utils/contaAcesso";
import { CampoFuncoes } from "./CampoFuncoes";
import { CamposContaAcesso } from "./CamposContaAcesso";

interface AcessoFuncionarioPanelProps {
  funcionario: Funcionario;
  /** Indica se o funcionário é a própria pessoa autenticada. */
  ehUsuarioAtual: boolean;
  salvando: boolean;
  onCriarConta: (request: ContaAcessoRequest) => Promise<void>;
  onDefinirFuncoes: (funcoes: FuncaoAcesso[]) => Promise<void>;
  onRedefinirSenha: (novaSenha: string) => Promise<void>;
}

/**
 * Gerencia a conta de acesso de um funcionário: criação da conta,
 * funções de acesso e redefinição da senha temporária.
 * As regras (como não remover o último administrador) também são validadas pela API.
 */
export function AcessoFuncionarioPanel({
  funcionario,
  ehUsuarioAtual,
  salvando,
  onCriarConta,
  onDefinirFuncoes,
  onRedefinirSenha,
}: AcessoFuncionarioPanelProps) {
  const conta = funcionario.conta;

  const [novaConta, setNovaConta] = useState<ValoresContaAcesso>(CONTA_ACESSO_VAZIA);
  const [errosNovaConta, setErrosNovaConta] = useState<ErrosContaAcesso>({});
  const [funcoes, setFuncoes] = useState<FuncaoAcesso[]>(conta?.funcoes ?? []);
  const [erroFuncoes, setErroFuncoes] = useState<string>();
  const [senhaTemporaria, setSenhaTemporaria] = useState("");
  const [erroSenha, setErroSenha] = useState<string>();
  const [senhaGerada, setSenhaGerada] = useState<string | null>(null);

  const funcoesAlteradas =
    conta !== null &&
    (funcoes.length !== conta.funcoes.length ||
      funcoes.some((funcao) => !conta.funcoes.includes(funcao)));

  async function criarConta(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();

    const erros = validarContaAcesso(novaConta);
    setErrosNovaConta(erros);

    if (Object.keys(erros).length > 0) {
      return;
    }

    try {
      await onCriarConta(criarContaAcessoRequest(novaConta));
    } catch {
      // A página apresenta a falha usando uma notificação SweetAlert2.
    }
  }

  async function salvarFuncoes(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();

    if (funcoes.length === 0) {
      setErroFuncoes("Selecione ao menos uma função.");
      return;
    }

    try {
      await onDefinirFuncoes(funcoes);
    } catch {
      // A página apresenta a falha usando uma notificação SweetAlert2.
    }
  }

  async function redefinirSenha(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();

    if (!senhaAtendePolitica(senhaTemporaria)) {
      setErroSenha("A senha temporária não atende a todos os requisitos.");
      return;
    }

    try {
      await onRedefinirSenha(senhaTemporaria);
    } catch {
      // A página apresenta a falha usando uma notificação SweetAlert2.
    }
  }

  if (!conta) {
    if (!funcionario.ativo) {
      return (
        <p className="client-form-intro">
          {funcionario.nome} está desativado. Ative o funcionário para criar o acesso ao
          sistema.
        </p>
      );
    }

    return (
      <form className="client-form" onSubmit={criarConta} noValidate>
        <div className="client-form-section">
          <h3>Criar conta de acesso</h3>
          <p className="client-form-intro">
            {funcionario.nome} ainda não acessa o sistema. Defina o login, a senha temporária
            e as funções.
          </p>

          <CamposContaAcesso
            idBase="acesso-nova-conta"
            valores={novaConta}
            erros={errosNovaConta}
            desabilitado={salvando}
            onChange={(alteracoes) => {
              setNovaConta((atual) => ({ ...atual, ...alteracoes }));
              setErrosNovaConta({});
            }}
          />

          <div className="client-form-actions">
            <button className="sale-primary-button" type="submit" disabled={salvando}>
              {salvando ? "Salvando..." : "Criar conta"}
            </button>
          </div>
        </div>
      </form>
    );
  }

  return (
    <div className="employee-access">
      <dl className="employee-access-summary">
        <div>
          <dt>Login</dt>
          <dd>{conta.login}</dd>
        </div>
        <div>
          <dt>Situação da conta</dt>
          <dd>
            {!funcionario.ativo
              ? "Funcionário desativado"
              : conta.bloqueada
                ? "Bloqueada temporariamente por tentativas inválidas"
                : conta.deveTrocarSenha
                  ? "Aguardando a troca da senha temporária"
                  : "Ativa"}
          </dd>
        </div>
      </dl>

      <form className="client-form-section" onSubmit={salvarFuncoes} noValidate>

        {ehUsuarioAtual && conta.funcoes.includes("Administrador") && (
          <p className="client-form-intro">
            Você não pode remover a sua própria função de Administrador.
          </p>
        )}

        <CampoFuncoes
          idBase="acesso-funcoes"
          selecionadas={funcoes}
          onChange={(selecionadas) => {
            setFuncoes(selecionadas);
            setErroFuncoes(undefined);
          }}
          erro={erroFuncoes}
          desabilitado={salvando}
          bloqueadas={
            ehUsuarioAtual && conta.funcoes.includes("Administrador")
              ? ["Administrador"]
              : []
          }
        />

        <div className="client-form-actions">
          <button
            className="sale-primary-button"
            type="submit"
            disabled={salvando || !funcoesAlteradas}
          >
            {salvando ? "Salvando..." : "Salvar funções"}
          </button>
        </div>
      </form>

      <form className="client-form-section" onSubmit={redefinirSenha} noValidate>
        <h3>Redefinir senha</h3>

        {ehUsuarioAtual ? (
          <p className="client-form-intro">
            Para trocar a sua própria senha, use "Alterar senha" no menu.
          </p>
        ) : (
          <>
            <p className="client-form-intro">
              Define uma senha temporária, desbloqueia a conta e encerra as sessões abertas.
              O funcionário precisará trocá-la no próximo acesso.
            </p>

            <div className="client-form-grid">
              <CampoSenha
                id="acesso-redefinir-senha"
                rotulo="Nova senha temporária"
                valor={senhaTemporaria}
                onChange={(valor) => {
                  setSenhaTemporaria(valor);
                  setErroSenha(undefined);
                }}
                autoComplete="new-password"
                erro={erroSenha}
                desabilitado={salvando}
              />

              <div className="employee-password-generator">
                <button
                  className="client-secondary-button"
                  type="button"
                  onClick={() => {
                    const senha = gerarSenhaTemporaria();
                    setSenhaTemporaria(senha);
                    setSenhaGerada(senha);
                    setErroSenha(undefined);
                  }}
                  disabled={salvando}
                >
                  Gerar senha temporária
                </button>

                {senhaGerada !== null && senhaGerada === senhaTemporaria && (
                  <output
                    className="employee-generated-password"
                    htmlFor="acesso-redefinir-senha"
                  >
                    Senha gerada: <strong>{senhaGerada}</strong>
                  </output>
                )}
              </div>
            </div>

            <RequisitosSenha senha={senhaTemporaria} />

            <div className="client-form-actions">
              <button className="sale-primary-button" type="submit" disabled={salvando}>
                {salvando ? "Salvando..." : "Redefinir senha"}
              </button>
            </div>
          </>
        )}
      </form>
    </div>
  );
}
