import type { FuncaoAcesso } from "../../autenticacao/types/autenticacao";

/**
 * Resumo do que cada função permite, exibido ao escolher as funções de uma conta.
 * As permissões efetivas são definidas e verificadas pela API.
 */
export const DESCRICAO_FUNCOES: Record<FuncaoAcesso, string> = {
  Administrador: "Acesso total, inclusive funcionários, contas e permissões.",
  Gerente:
    "Vendas, clientes, produtos, indicadores e consulta de funcionários.",
  Caixa: "Registro e consulta de vendas; cadastro e edição de clientes.",
  Estoquista: "Consulta, cadastro e edição de produtos.",
};
