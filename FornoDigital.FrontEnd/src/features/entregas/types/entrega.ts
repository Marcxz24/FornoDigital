/**
 * Status da entrega na API: 1 Pendente, 2 Em andamento, 3 Concluída, 4 Cancelada.
 */
export type StatusEntrega = 1 | 2 | 3 | 4;

/**
 * Nome exibido de cada status da entrega.
 */
export const STATUS_ENTREGA: Record<StatusEntrega, string> = {
  1: "Pendente",
  2: "Em andamento",
  3: "Concluída",
  4: "Cancelada",
};

/**
 * Entrega devolvida pela API, com cliente, valor da venda e entregador.
 */
export interface Entrega {
  id: string;
  vendaId: string;
  clienteId: string | null;
  nomeCliente: string | null;
  totalVenda: number;
  status: StatusEntrega;
  cep: string | null;
  rua: string;
  numero: string;
  complemento: string | null;
  bairro: string;
  cidade: string;
  referencia: string | null;
  telefoneContato: string;
  observacoes: string | null;
  entregadorId: string | null;
  nomeEntregador: string | null;
  dataCriacao: string;
  dataInicio: string | null;
  dataConclusao: string | null;
  dataCancelamento: string | null;
  motivoCancelamento: string | null;
}

/**
 * Entregador devolvido pela API. Entregadores não possuem acesso ao sistema.
 */
export interface Entregador {
  id: string;
  nome: string;
  telefone: string | null;
  ativo: boolean;
  dataCadastro: string;
}

/**
 * Corpo enviado para cadastrar ou editar um entregador.
 */
export interface EntregadorRequest {
  nome: string;
  telefone: string | null;
}

/**
 * Quantidade de entregas de um bairro ou entregador, por status.
 */
export interface ResumoEntregasGrupo {
  chave: string;
  nome: string;
  total: number;
  pendentes: number;
  emAndamento: number;
  concluidas: number;
  canceladas: number;
}

/**
 * Quantidade de entregas agrupadas por bairro e por entregador.
 */
export interface ResumoEntregas {
  porBairro: ResumoEntregasGrupo[];
  porEntregador: ResumoEntregasGrupo[];
}

/**
 * Campos aceitos pela API para ordenar a listagem de entregas.
 */
export type OrdenacaoEntrega = "dataCriacao" | "bairro" | "status";

/**
 * Filtros da listagem de entregas. São enviados juntos à API.
 */
export interface FiltrosEntrega {
  status: StatusEntrega | null;
  bairro: string;
  entregadorId: string;
  dataInicio: string;
  dataFim: string;
}

/**
 * Identifica uma venda de forma curta para a equipe (primeiros caracteres do identificador).
 */
export function codigoCurtoVenda(vendaId: string): string {
  return vendaId.slice(0, 8).toUpperCase();
}
