import {
  useCallback,
  useEffect,
  useMemo,
  useRef,
  useState,
  type ReactNode,
} from "react";
import {
  alterarSenha as alterarSenhaApi,
  entrar as entrarApi,
  obterSessao,
  sair as sairApi,
} from "../../../infrastructure/api/authApi";
import { definirAoExpirarSessao } from "../../../infrastructure/api/httpClient";
import { notificar } from "../../../shared/utils/notificacoes";
import type {
  AlterarSenhaRequest,
  LoginRequest,
  Permissao,
  SessaoUsuario,
} from "../types/autenticacao";
import {
  ContextoAutenticacao,
  type ValorAutenticacao,
} from "./contextoAutenticacao";

interface AuthProviderProps {
  children: ReactNode;
}

/**
 * Mantém a sessão do funcionário em memória.
 *
 * - Nenhum token é salvo no navegador: a API mantém a sessão em um cookie HttpOnly.
 * - Ao abrir a aplicação, consulta /api/auth/me para restaurar a sessão existente.
 * - Quando a API responde 401 (sessão expirada ou encerrada), volta para o login.
 */
export function AuthProvider({ children }: AuthProviderProps) {
  const [sessao, setSessao] = useState<SessaoUsuario | null>(null);
  const [carregando, setCarregando] = useState(true);
  const sessaoAtiva = useRef(false);

  useEffect(() => {
    sessaoAtiva.current = sessao !== null;
  }, [sessao]);

  useEffect(() => {
    let ativo = true;

    obterSessao()
      .then(
        (sessaoAtual) => {
          if (ativo) {
            setSessao(sessaoAtual);
          }
        },
        () => {
          // Sem sessão válida: a tela de login é exibida.
        },
      )
      .finally(() => {
        if (ativo) {
          setCarregando(false);
        }
      });

    return () => {
      ativo = false;
    };
  }, []);

  useEffect(
    () =>
      definirAoExpirarSessao(() => {
        if (sessaoAtiva.current) {
          sessaoAtiva.current = false;
          void notificar("warning", "Sua sessão terminou. Entre novamente.");
        }

        setSessao(null);
      }),
    [],
  );

  const entrar = useCallback(async (request: LoginRequest) => {
    const novaSessao = await entrarApi(request);
    setSessao(novaSessao);

    return novaSessao;
  }, []);

  const sair = useCallback(async () => {
    try {
      await sairApi();
    } finally {
      sessaoAtiva.current = false;
      setSessao(null);
    }
  }, []);

  const alterarSenha = useCallback(async (request: AlterarSenhaRequest) => {
    await alterarSenhaApi(request);

    // A API renova o cookie; a sessão é consultada de novo para obter as permissões.
    setSessao(await obterSessao());
  }, []);

  const possuiPermissao = useCallback(
    (permissao: Permissao) => sessao?.permissoes.includes(permissao) ?? false,
    [sessao],
  );

  const valor = useMemo<ValorAutenticacao>(
    () => ({
      sessao,
      carregando,
      entrar,
      sair,
      alterarSenha,
      possuiPermissao,
    }),
    [sessao, carregando, entrar, sair, alterarSenha, possuiPermissao],
  );

  return (
    <ContextoAutenticacao.Provider value={valor}>
      {children}
    </ContextoAutenticacao.Provider>
  );
}
