import { createContext } from "react";
import type {
  AlterarSenhaRequest,
  LoginRequest,
  Permissao,
  SessaoUsuario,
} from "../types/autenticacao";

/**
 * Dados e ações da sessão disponibilizados para toda a aplicação.
 */
export interface ValorAutenticacao {
  /** Sessão atual, ou null quando ninguém está autenticado. */
  sessao: SessaoUsuario | null;
  /** Verdadeiro enquanto a sessão salva no cookie está sendo verificada. */
  carregando: boolean;
  entrar: (request: LoginRequest) => Promise<SessaoUsuario>;
  sair: () => Promise<void>;
  alterarSenha: (request: AlterarSenhaRequest) => Promise<void>;
  /**
   * Informa se a sessão possui a permissão. Serve apenas para adaptar a interface:
   * a API valida cada permissão novamente em todas as requisições.
   */
  possuiPermissao: (permissao: Permissao) => boolean;
}

/**
 * Contexto da sessão. Use o hook useAutenticacao para acessá-lo.
 */
export const ContextoAutenticacao = createContext<ValorAutenticacao | null>(
  null,
);
