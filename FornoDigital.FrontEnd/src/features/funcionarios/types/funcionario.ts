import type { FuncaoAcesso } from "../../autenticacao/types/autenticacao";

/**
 * Situação da conta de acesso de um funcionário. A API nunca envia senha nem hash.
 */
export interface ContaAcesso {
  /** Login usado para entrar no sistema. */
  login: string;
  /** Funções de acesso atribuídas. */
  funcoes: FuncaoAcesso[];
  /** Bloqueio temporário por tentativas de login inválidas. */
  bloqueada: boolean;
  /** A troca de senha será exigida no próximo acesso. */
  deveTrocarSenha: boolean;
}

/**
 * Funcionário recebido da API.
 */
export interface Funcionario {
  id: string;
  nome: string;
  cpf: string | null;
  telefone: string | null;
  email: string | null;
  cargo: string | null;
  /** Data no formato yyyy-MM-dd, quando informada. */
  dataContratacao: string | null;
  ativo: boolean;
  /** Data e hora UTC do cadastro. */
  dataCadastro: string;
  /** Data e hora UTC da última alteração cadastral, ou null. */
  dataAtualizacao: string | null;
  /** Conta de acesso; null quando o funcionário não acessa o sistema. */
  conta: ContaAcesso | null;
}

/**
 * Dados cadastrais enviados no cadastro e na edição.
 * Campos opcionais vazios são enviados como null.
 */
export interface FuncionarioDadosRequest {
  nome: string;
  cpf: string | null;
  telefone: string | null;
  email: string | null;
  cargo: string | null;
  dataContratacao: string | null;
}

/**
 * Dados da conta de acesso. A senha é temporária: a troca é exigida no primeiro acesso.
 */
export interface ContaAcessoRequest {
  login: string;
  senha: string;
  funcoes: FuncaoAcesso[];
}

/**
 * Corpo do cadastro de funcionário, com a conta de acesso opcional.
 */
export interface CadastrarFuncionarioRequest extends FuncionarioDadosRequest {
  conta: ContaAcessoRequest | null;
}

/**
 * Campos aceitos pela API para ordenar a listagem de funcionários.
 */
export type OrdenacaoFuncionario = "nome" | "cargo" | "dataCadastro";

/**
 * Filtro de situação da listagem.
 */
export type FiltroFuncionario = "todos" | "ativos" | "inativos";
