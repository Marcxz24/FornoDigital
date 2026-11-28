import { useState, type FormEvent } from "react";
import { notificar } from "../../../shared/utils/notificacoes";
import { CampoSenha } from "../components/CampoSenha";
import { useAutenticacao } from "../hooks/useAutenticacao";

interface LoginPageProps {
  theme: "light" | "dark";
  onToggleTheme: () => void;
}

interface ErrosLogin {
  login?: string;
  senha?: string;
}

/**
 * Tela de entrada no sistema. As credenciais são enviadas à API, que cria
 * a sessão em um cookie HttpOnly; nada é salvo no navegador pelo frontend.
 */
export function LoginPage({ theme, onToggleTheme }: LoginPageProps) {
  const { entrar } = useAutenticacao();
  const [login, setLogin] = useState("");
  const [senha, setSenha] = useState("");
  const [erros, setErros] = useState<ErrosLogin>({});
  const [enviando, setEnviando] = useState(false);

  /**
   * Valida o preenchimento e envia as credenciais.
   * A mensagem de falha vem da API e é a mesma para login inexistente e senha incorreta.
   */
  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();

    const errosEncontrados: ErrosLogin = {};

    if (!login.trim()) {
      errosEncontrados.login = "Informe o login.";
    }

    if (!senha) {
      errosEncontrados.senha = "Informe a senha.";
    }

    setErros(errosEncontrados);

    if (Object.keys(errosEncontrados).length > 0) {
      return;
    }

    setEnviando(true);

    try {
      const sessao = await entrar({ login: login.trim(), senha });
      const primeiroNome = sessao.nome.split(" ")[0] || sessao.login;

      void notificar("success", `Olá, ${primeiroNome}!`);
    } catch (error: unknown) {
      setSenha("");
      void notificar(
        "error",
        error instanceof Error ? error.message : "Não foi possível entrar.",
      );
    } finally {
      setEnviando(false);
    }
  }

  return (
    <main className="auth-page">
      <button
        className="theme-toggle auth-theme-toggle"
        type="button"
        onClick={onToggleTheme}
        aria-label={`Mudar para o tema ${theme === "light" ? "escuro" : "claro"}`}
        aria-pressed={theme === "dark"}
      >
        <span aria-hidden="true">{theme === "light" ? "☾" : "☀"}</span>
        <span>{theme === "light" ? "Tema escuro" : "Tema claro"}</span>
      </button>

      <section className="auth-card" aria-labelledby="auth-title">
        <div className="auth-brand">
          <img
            className="auth-brand-logo"
            src="/branding/forno-digital-icon.png"
            alt=""
            aria-hidden="true"
          />
          <span className="auth-brand-name">Forno Digital</span>
        </div>

        <div className="auth-heading">
          <p className="eyebrow">Acesso restrito</p>
          <h1 id="auth-title">Entrar no sistema</h1>
          <p className="auth-subtitle">
            Use o login e a senha fornecidos pelo administrador.
          </p>
        </div>

        <form className="auth-form" onSubmit={handleSubmit} noValidate>
          <label className="client-form-field" htmlFor="login-usuario">
            Login <span aria-hidden="true">*</span>
            <input
              id="login-usuario"
              name="login"
              type="text"
              autoComplete="username"
              autoCapitalize="none"
              spellCheck={false}
              maxLength={50}
              value={login}
              onChange={(event) => {
                setLogin(event.target.value);
                setErros((atuais) => ({ ...atuais, login: undefined }));
              }}
              required
              autoFocus
              disabled={enviando}
              aria-invalid={Boolean(erros.login)}
              aria-describedby={erros.login ? "login-usuario-error" : undefined}
            />
            {erros.login && (
              <span className="client-field-error" id="login-usuario-error" role="alert">
                {erros.login}
              </span>
            )}
          </label>

          <CampoSenha
            id="login-senha"
            rotulo="Senha"
            valor={senha}
            onChange={(valor) => {
              setSenha(valor);
              setErros((atuais) => ({ ...atuais, senha: undefined }));
            }}
            autoComplete="current-password"
            erro={erros.senha}
            desabilitado={enviando}
          />

          <button
            className="sale-primary-button auth-submit"
            type="submit"
            disabled={enviando}
          >
            {enviando ? "Entrando..." : "Entrar"}
          </button>
        </form>

        <p className="auth-help">
          Esqueceu a senha? Peça a um administrador para redefini-la.
        </p>
      </section>
    </main>
  );
}
