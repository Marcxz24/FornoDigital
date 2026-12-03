import type {
  ClienteFidelidade,
  ExtratoFidelidade,
  FiltroClienteFidelidade,
  OrdenacaoClienteFidelidade,
  RegrasFidelidade,
} from "../../features/fidelidade/types/fidelidade";
import type {
  ParametrosListagem,
  ResultadoPaginado,
} from "../../shared/types/paginacao";
import { montarQueryString } from "../../shared/utils/paginacao";
import { getJson, postNoContent } from "./httpClient";

/**
 * Busca uma página de clientes com o saldo de pontos.
 */
export function listarClientesFidelidade(
  parametros: ParametrosListagem<OrdenacaoClienteFidelidade, FiltroClienteFidelidade>,
): Promise<ResultadoPaginado<ClienteFidelidade>> {
  const query = montarQueryString({
    page: parametros.pagina,
    pageSize: parametros.tamanhoPagina,
    search: parametros.busca,
    somenteComSaldo: parametros.filtro === "comSaldo" ? "true" : null,
    sortBy: parametros.ordenacao.campo,
    sortDirection: parametros.ordenacao.direcao,
  });

  return getJson<ResultadoPaginado<ClienteFidelidade>>(`/api/fidelidade/clientes${query}`);
}

/**
 * Busca o saldo e uma página das movimentações de pontos do cliente.
 */
export function obterExtratoFidelidade(clienteId: string, pagina: number): Promise<ExtratoFidelidade> {
  return getJson<ExtratoFidelidade>(
    `/api/fidelidade/clientes/${encodeURIComponent(clienteId)}/extrato${montarQueryString({ page: pagina, pageSize: 20 })}`,
  );
}

/**
 * Registra um ajuste manual: pontos positivos creditam e negativos debitam.
 */
export function ajustarPontos(clienteId: string, pontos: number, justificativa: string): Promise<void> {
  return postNoContent(`/api/fidelidade/clientes/${encodeURIComponent(clienteId)}/ajustes`, {
    pontos,
    justificativa,
  });
}

/**
 * Busca as regras do programa de fidelidade em vigor.
 */
export function obterRegrasFidelidade(): Promise<RegrasFidelidade> {
  return getJson<RegrasFidelidade>("/api/fidelidade/regras");
}
