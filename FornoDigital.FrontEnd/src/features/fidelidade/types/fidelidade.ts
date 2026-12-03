import type { ResultadoPaginado } from "../../../shared/types/paginacao";

/**
 * Tipo da movimentação de pontos: 1 Acúmulo, 2 Resgate, 3 Ajuste manual.
 */
export type TipoMovimentacaoPontos = 1 | 2 | 3 | 4 | 5;

/**
 * Nome exibido de cada tipo de movimentação de pontos.
 */
export const TIPO_MOVIMENTACAO: Record<TipoMovimentacaoPontos, string> = {
  1: "Compra",
  2: "Resgate",
  3: "Ajuste manual",
  4: "Estorno",
  5: "Expiração",
};

/**
 * Cliente com o saldo atual de pontos.
 */
export interface ClienteFidelidade {
  clienteId: string;
  nome: string;
  cpf: string | null;
  telefone: string | null;
  saldoPontos: number;
}

/**
 * Movimentação do extrato. Pontos positivos creditam e negativos debitam.
 */
export interface MovimentacaoPontos {
  id: string;
  tipo: TipoMovimentacaoPontos;
  pontos: number;
  descricao: string;
  vendaId: string | null;
  justificativa: string | null;
  nomeFuncionario: string | null;
  dataCriacao: string;
}

/**
 * Cliente, saldo e uma página das movimentações.
 */
export interface ExtratoFidelidade {
  cliente: ClienteFidelidade;
  movimentacoes: ResultadoPaginado<MovimentacaoPontos>;
}

/**
 * Regras do programa de fidelidade em vigor, definidas no backend.
 */
export interface RegrasFidelidade {
  pontosPorReal: number;
  pontosMinimosResgate: number;
  valorPorPonto: number;
  percentualMaximoResgate: number;
}

/**
 * Campos aceitos pela API para ordenar a listagem de clientes.
 */
export type OrdenacaoClienteFidelidade = "saldo" | "nome";

/** "comSaldo" mostra apenas clientes com pontos. */
export type FiltroClienteFidelidade = "todos" | "comSaldo";
