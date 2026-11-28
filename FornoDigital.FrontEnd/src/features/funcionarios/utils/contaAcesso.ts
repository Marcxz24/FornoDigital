import type { FuncaoAcesso } from "../../autenticacao/types/autenticacao";
import { senhaAtendePolitica } from "../../autenticacao/utils/politicaSenha";
import type { ContaAcessoRequest } from "../types/funcionario";

/**
 * Valores digitados nos campos da conta de acesso.
 */
export interface ValoresContaAcesso {
  login: string;
  senha: string;
  confirmacao: string;
  funcoes: FuncaoAcesso[];
}

export type ErrosContaAcesso = Partial<Record<keyof ValoresContaAcesso, string>>;

/**
 * Valores iniciais de uma nova conta de acesso.
 */
export const CONTA_ACESSO_VAZIA: ValoresContaAcesso = {
  login: "",
  senha: "",
  confirmacao: "",
  funcoes: [],
};

/**
 * Valida os campos da conta com as mesmas regras da API.
 */
export function validarContaAcesso(
  valores: ValoresContaAcesso,
): ErrosContaAcesso {
  const erros: ErrosContaAcesso = {};
  const login = valores.login.trim();

  if (login.length < 3 || login.length > 50) {
    erros.login = "O login deve ter entre 3 e 50 caracteres.";
  } else if (!/^[a-zA-Z0-9._@+-]+$/.test(login)) {
    erros.login =
      "Use apenas letras sem acento, números e os caracteres - . _ @ +";
  }

  if (!senhaAtendePolitica(valores.senha)) {
    erros.senha = "A senha temporária não atende a todos os requisitos.";
  }

  if (valores.confirmacao !== valores.senha) {
    erros.confirmacao = "A confirmação não corresponde à senha.";
  }

  if (valores.funcoes.length === 0) {
    erros.funcoes = "Selecione ao menos uma função.";
  }

  return erros;
}

/**
 * Monta o corpo da conta de acesso no formato da API.
 */
export function criarContaAcessoRequest(
  valores: ValoresContaAcesso,
): ContaAcessoRequest {
  return {
    login: valores.login.trim(),
    senha: valores.senha,
    funcoes: valores.funcoes,
  };
}
