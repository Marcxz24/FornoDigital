import type {
  Entrega,
  Entregador,
  EntregadorRequest,
  OrdenacaoEntrega,
  ResumoEntregas,
  StatusEntrega,
} from "../../features/entregas/types/entrega";
import type {
  ParametrosListagem,
  ResultadoPaginado,
} from "../../shared/types/paginacao";
import { montarQueryString } from "../../shared/utils/paginacao";
import { getJson, getJsonOuNulo, patchJson, postJson, putJson } from "./httpClient";

/**
 * Busca uma página de entregas. O filtro é a query string montada pela tela
 * (status, bairro, entregador e período); paginação e ordenação vêm do hook.
 */
export function listarEntregas(
  parametros: ParametrosListagem<OrdenacaoEntrega, string>,
): Promise<ResultadoPaginado<Entrega>> {
  const query = montarQueryString({
    page: parametros.pagina,
    pageSize: parametros.tamanhoPagina,
    search: parametros.busca,
    sortBy: parametros.ordenacao.campo,
    sortDirection: parametros.ordenacao.direcao,
  });
  const filtros = parametros.filtro ? `${query ? "&" : "?"}${parametros.filtro}` : "";

  return getJson<ResultadoPaginado<Entrega>>(`/api/entregas${query}${filtros}`);
}

/**
 * Quantidade de entregas por bairro e por entregador no período.
 */
export function obterResumoEntregas(dataInicio: string | null, dataFim: string | null): Promise<ResumoEntregas> {
  return getJson<ResumoEntregas>(
    `/api/entregas/resumo${montarQueryString({ dataInicio, dataFim })}`,
  );
}

/**
 * Entrega da venda, ou null quando a venda não é para entrega.
 */
export function obterEntregaDaVenda(vendaId: string): Promise<Entrega | null> {
  return getJsonOuNulo<Entrega>(`/api/entregas/por-venda/${encodeURIComponent(vendaId)}`);
}

/**
 * Altera o status da entrega. O motivo é obrigatório no cancelamento.
 */
export function atualizarStatusEntrega(
  id: string,
  status: StatusEntrega,
  motivo: string | null,
): Promise<Entrega> {
  return patchJson<{ status: StatusEntrega; motivo: string | null }, Entrega>(
    `/api/entregas/${encodeURIComponent(id)}/status`,
    { status, motivo },
  );
}

/**
 * Define ou troca o entregador de uma entrega em aberto.
 */
export function atribuirEntregador(id: string, entregadorId: string): Promise<Entrega> {
  return patchJson<{ entregadorId: string }, Entrega>(
    `/api/entregas/${encodeURIComponent(id)}/entregador`,
    { entregadorId },
  );
}

/**
 * Lista os entregadores. Com somenteAtivos, omite os inativos.
 */
export function listarEntregadores(somenteAtivos = false): Promise<Entregador[]> {
  return getJson<Entregador[]>(`/api/entregadores${somenteAtivos ? "?somenteAtivos=true" : ""}`);
}

/**
 * Cadastra um entregador.
 */
export function cadastrarEntregador(request: EntregadorRequest): Promise<Entregador> {
  return postJson<EntregadorRequest, Entregador>("/api/entregadores", request);
}

/**
 * Edita o nome e o telefone de um entregador.
 */
export function editarEntregador(id: string, request: EntregadorRequest): Promise<Entregador> {
  return putJson<EntregadorRequest, Entregador>(`/api/entregadores/${encodeURIComponent(id)}`, request);
}

/**
 * Ativa ou desativa um entregador.
 */
export function alterarStatusEntregador(id: string, ativo: boolean): Promise<Entregador> {
  return patchJson<{ ativo: boolean }, Entregador>(
    `/api/entregadores/${encodeURIComponent(id)}/status`,
    { ativo },
  );
}
