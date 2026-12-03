/**
 * Situação da oferta: 1 Agendada, 2 Ativa, 3 Encerrada, 4 Cancelada, 5 Esgotada.
 */
export type SituacaoOferta = 1 | 2 | 3 | 4 | 5;

/**
 * Nome exibido de cada situação da oferta.
 */
export const SITUACAO_OFERTA: Record<SituacaoOferta, string> = {
  1: "Agendada",
  2: "Ativa",
  3: "Encerrada",
  4: "Cancelada",
  5: "Esgotada",
};

/**
 * Oferta devolvida pela API, com o preço atual do produto e a situação no momento da consulta.
 */
export interface Oferta {
  id: string;
  titulo: string;
  descricao: string | null;
  produtoId: string;
  nomeProduto: string;
  /** Preço atual do produto. */
  precoProduto: number;
  precoPromocional: number;
  inicioUtc: string;
  fimUtc: string;
  quantidadeLimite: number | null;
  quantidadeVendida: number;
  limitePorCliente: number | null;
  situacao: SituacaoOferta;
  dataCriacao: string;
}

/**
 * Corpo enviado para cadastrar ou editar uma oferta. Na edição, o produto não é enviado.
 */
export interface OfertaRequest {
  titulo: string;
  descricao: string | null;
  produtoId: string | null;
  precoPromocional: number;
  inicio: string;
  fim: string;
  quantidadeLimite: number | null;
  limitePorCliente: number | null;
}

/**
 * Campos aceitos pela API para ordenar a listagem de ofertas.
 */
export type OrdenacaoOferta = "inicio" | "titulo" | "fim";

/** Filtro por situação ("todas" ou o código da situação). */
export type FiltroOferta = "todas" | `${SituacaoOferta}`;
