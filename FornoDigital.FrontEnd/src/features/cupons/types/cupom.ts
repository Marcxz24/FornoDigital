/** Tipo de desconto: 1 Valor fixo, 2 Percentual. */
export type TipoDescontoCupom = 1 | 2;

/** Situação: 1 Ativo, 2 Agendado, 3 Expirado, 4 Esgotado, 5 Inativo. */
export type SituacaoCupom = 1 | 2 | 3 | 4 | 5;

/**
 * Nome exibido de cada situação do cupom.
 */
export const SITUACAO_CUPOM: Record<SituacaoCupom, string> = {
  1: "Ativo",
  2: "Agendado",
  3: "Expirado",
  4: "Esgotado",
  5: "Inativo",
};

/**
 * Cupom devolvido pela API, com a quantidade de usos, o total concedido e a situação atual.
 */
export interface Cupom {
  id: string;
  codigo: string;
  descricao: string;
  tipo: TipoDescontoCupom;
  valor: number;
  valorMinimoCompra: number | null;
  descontoMaximo: number | null;
  inicioUtc: string;
  fimUtc: string;
  limiteUtilizacoes: number | null;
  limitePorCliente: number | null;
  ativo: boolean;
  quantidadeUtilizada: number;
  totalDescontado: number;
  situacao: SituacaoCupom;
  dataCriacao: string;
}

/**
 * Corpo enviado para cadastrar ou editar um cupom. Na edição, o código não é enviado.
 */
export interface CupomRequest {
  codigo: string | null;
  descricao: string;
  tipo: TipoDescontoCupom;
  valor: number;
  valorMinimoCompra: number | null;
  descontoMaximo: number | null;
  inicio: string;
  fim: string;
  limiteUtilizacoes: number | null;
  limitePorCliente: number | null;
}

/**
 * Uso de um cupom em uma venda.
 */
export interface UtilizacaoCupom {
  id: string;
  vendaId: string;
  clienteId: string | null;
  nomeCliente: string | null;
  valorDesconto: number;
  dataCriacao: string;
}

/**
 * Campos aceitos pela API para ordenar a listagem de cupons.
 */
export type OrdenacaoCupom = "dataCadastro" | "codigo" | "validade" | "utilizacoes";

/**
 * Filtro da listagem: "todos" ou o código da situação.
 */
export type FiltroCupom = "todos" | `${SituacaoCupom}`;
