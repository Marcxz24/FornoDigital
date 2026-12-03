/**
 * Funções de acesso aceitas pela API.
 */
export type FuncaoAcesso = "Administrador" | "Gerente" | "Caixa" | "Estoquista";

/**
 * Todas as funções, na ordem em que são exibidas.
 */
export const FUNCOES_ACESSO: readonly FuncaoAcesso[] = [
  "Administrador",
  "Gerente",
  "Caixa",
  "Estoquista",
];

/**
 * Permissões calculadas pela API a partir das funções da conta.
 * Cada nome corresponde a uma política de autorização do backend.
 */
export type Permissao =
  | "GerenciarFuncionarios"
  | "ConsultarFuncionarios"
  | "VisualizarIndicadores"
  | "OperarVendas"
  | "ConsultarClientes"
  | "EditarClientes"
  | "ExcluirClientes"
  | "ConsultarProdutos"
  | "EditarProdutos"
  | "AlterarDisponibilidadeProdutos"
  | "ConsultarEntregas"
  | "AtualizarEntregas"
  | "GerenciarEntregadores"
  | "ConsultarFidelidade"
  | "AjustarPontos"
  | "ConsultarOfertas"
  | "GerenciarOfertas"
  | "GerenciarCupons";

/**
 * Dados da sessão atual devolvidos pela API. Não contém senha nem token:
 * a sessão é mantida pelo navegador em um cookie HttpOnly.
 */
export interface SessaoUsuario {
  funcionarioId: string;
  nome: string;
  login: string;
  funcoes: FuncaoAcesso[];
  /** Vazio enquanto a troca de senha for obrigatória. */
  permissoes: Permissao[];
  deveTrocarSenha: boolean;
}

/**
 * Credenciais enviadas para entrar no sistema.
 */
export interface LoginRequest {
  login: string;
  senha: string;
}

/**
 * Dados para a pessoa autenticada trocar a própria senha.
 */
export interface AlterarSenhaRequest {
  senhaAtual: string;
  novaSenha: string;
}
