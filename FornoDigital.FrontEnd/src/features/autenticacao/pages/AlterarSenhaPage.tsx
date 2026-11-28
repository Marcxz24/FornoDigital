import { useState, type FormEvent } from "react";
import { notificar } from "../../../shared/utils/notificacoes";
import { CampoSenha } from "../components/CampoSenha";
import { RequisitosSenha } from "../components/RequisitosSenha";
import { useAutenticacao } from "../hooks/useAutenticacao";
import { senhaAtendePolitica } from "../utils/politicaSenha";

interface AlterarSenhaPageProps {
  /**
   * Verdadeiro no primeiro acesso ou após uma redefinição: a pessoa só pode
   * usar o sistema depois de trocar a senha temporária.
   */
  obrigatoria: boolean;
  /** Chamado depois que a senha foi alterada (troca voluntária). */
  onConcluir?: () => void;
  /** Chamado ao cancelar a troca voluntária. */
  onCancelar?: () => void;
}

interface ErrosSenha {
  senhaAtual?: string;
  novaSenha?: string;
  confirmacao?: string;
}

/**
 * Troca da própria senha. É exibida sozinha quando a troca é obrigatória
 * e dentro do layout do sistema quando a pessoa escolhe trocar a senha.
 */
export function AlterarSenhaPage({
  obrigatoria,
  onConcluir,
  onCancelar,
}: AlterarSenhaPageProps) {
  const { sessao, alterarSenha, sair } = useAutenticacao();
  const [senhaAtual, setSenhaAtual] = useState("");
  const [novaSenha, setNovaSenha] = useState("");
  const [confirmacao, setConfirmacao] = useState("");
  const [erros, setErros] = useState<ErrosSenha>({});
  const [salvando, setSalvando] = useState(false);

  /**
   * Valida as regras básicas antes de enviar. A API confere a senha atual
   * e valida a política novamente.
   */
  function validar(): ErrosSenha {
    const errosEncontrados: ErrosSenha = {};

    if (!senhaAtual) {
      errosEncontrados.senhaAtual = obrigatoria
        ? "Informe a senha temporária recebida."
        : "Informe a senha atual.";
    }

    if (!senhaAtendePolitica(novaSenha)) {
      errosEncontrados.novaSenha = "A nova senha não atende a todos os requisitos.";
    } else if (novaSenha === senhaAtual) {
      errosEncontrados.novaSenha = "A nova senha deve ser diferente da atual.";
    }

    if (confirmacao !== novaSenha) {
      errosEncontrados.confirmacao = "A confirmação não corresponde à nova senha.";
    }

    return errosEncontrados;
  }

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();

    const errosEncontrados = validar();
    setErros(errosEncontrados);

    if (Object.keys(errosEncontrados).length > 0) {
      return;
    }

    setSalvando(true);

    try {
      await alterarSenha({ senhaAtual, novaSenha });
      void notificar("success", "Senha alterada com sucesso.");
      onConcluir?.();
    } catch (error: unknown) {
      void notificar(
        "error",
        error instanceof Error ? error.message : "Não foi possível alterar a senha.",
      );
      setSalvando(false);
    }
  }

  /**
   * Encerra a sessão sem trocar a senha (somente na troca obrigatória).
   */
  async function sairSemTrocar() {
    try {
      await sair();
    } catch {
      // A sessão local é encerrada mesmo que a API não responda.
    }
  }

  const formulario = (
    <form className="auth-form" onSubmit={handleSubmit} noValidate>
      <CampoSenha
        id="senha-atual"
        rotulo={obrigatoria ? "Senha temporária" : "Senha atual"}
        valor={senhaAtual}
        onChange={(valor) => {
          setSenhaAtual(valor);
          setErros((atuais) => ({ ...atuais, senhaAtual: undefined }));
        }}
        autoComplete="current-password"
        erro={erros.senhaAtual}
        desabilitado={salvando}
        autoFocus
      />

      <CampoSenha
        id="nova-senha"
        rotulo="Nova senha"
        valor={novaSenha}
        onChange={(valor) => {
          setNovaSenha(valor);
          setErros((atuais) => ({ ...atuais, novaSenha: undefined }));
        }}
        autoComplete="new-password"
        erro={erros.novaSenha}
        desabilitado={salvando}
      />

      <RequisitosSenha senha={novaSenha} />

      <CampoSenha
        id="confirmar-senha"
        rotulo="Confirmar nova senha"
        valor={confirmacao}
        onChange={(valor) => {
          setConfirmacao(valor);
          setErros((atuais) => ({ ...atuais, confirmacao: undefined }));
        }}
        autoComplete="new-password"
        erro={erros.confirmacao}
        desabilitado={salvando}
      />

      <div className="client-form-actions">
        {obrigatoria ? (
          <button
            className="sale-secondary-button"
            type="button"
            onClick={() => void sairSemTrocar()}
            disabled={salvando}
          >
            Sair
          </button>
        ) : (
          <button
            className="sale-secondary-button"
            type="button"
            onClick={onCancelar}
            disabled={salvando}
          >
            Cancelar
          </button>
        )}

        <button className="sale-primary-button" type="submit" disabled={salvando}>
          {salvando ? "Salvando..." : "Alterar senha"}
        </button>
      </div>
    </form>
  );

  if (obrigatoria) {
    return (
      <main className="auth-page">
        <section className="auth-card" aria-labelledby="trocar-senha-title">
          <div className="auth-heading">
            <p className="eyebrow">Primeiro acesso</p>
            <h1 id="trocar-senha-title">Defina uma nova senha</h1>
            <p className="auth-subtitle">
              {sessao ? `${sessao.nome}, a` : "A"} sua senha atual é temporária.
              Crie uma senha pessoal para continuar.
            </p>
          </div>

          {formulario}
        </section>
      </main>
    );
  }

  return (
    <main className="page-content clients-page">
      <header className="page-header clients-page-header">
        <div className="brand-mark" aria-hidden="true">
          <img
            className="brand-mark-image"
            src="/branding/forno-digital-icon.png"
            alt=""
          />
        </div>

        <div className="dashboard-heading">
          <p className="client-eyebrow">Minha conta</p>
          <h1>Alterar senha</h1>
          <p className="page-subtitle">
            Confirme a senha atual e escolha uma nova senha.
          </p>
        </div>
      </header>

      <section className="client-form-panel auth-panel">{formulario}</section>
    </main>
  );
}
