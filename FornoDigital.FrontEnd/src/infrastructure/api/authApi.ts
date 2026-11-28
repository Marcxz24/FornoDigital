import type {
  AlterarSenhaRequest,
  LoginRequest,
  SessaoUsuario,
} from "../../features/autenticacao/types/autenticacao";
import { getJson, postJson, postNoContent } from "./httpClient";

/**
 * Envia as credenciais. Em caso de sucesso, a API grava o cookie de sessão
 * (HttpOnly, inacessível ao JavaScript) e devolve os dados da sessão.
 */
export function entrar(request: LoginRequest): Promise<SessaoUsuario> {
  return postJson<LoginRequest, SessaoUsuario>("/api/auth/login", request);
}

/**
 * Encerra a sessão e remove o cookie.
 */
export function sair(): Promise<void> {
  return postNoContent("/api/auth/logout", {});
}

/**
 * Consulta a sessão atual. Usada para restaurar a sessão ao recarregar a página.
 * Responde 401 quando não há sessão válida.
 */
export function obterSessao(): Promise<SessaoUsuario> {
  return getJson<SessaoUsuario>("/api/auth/me");
}

/**
 * Troca a senha da pessoa autenticada. A API renova o cookie de sessão.
 */
export function alterarSenha(request: AlterarSenhaRequest): Promise<void> {
  return postNoContent("/api/auth/alterar-senha", request);
}
