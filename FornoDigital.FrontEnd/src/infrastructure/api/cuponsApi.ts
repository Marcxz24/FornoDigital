import type {
  Cupom,
  CupomRequest,
  FiltroCupom,
  OrdenacaoCupom,
  UtilizacaoCupom,
} from "../../features/cupons/types/cupom";
import type {
  ParametrosListagem,
  ResultadoPaginado,
} from "../../shared/types/paginacao";
import { montarQueryString } from "../../shared/utils/paginacao";
import { getJson, patchJson, postJson, putJson } from "./httpClient";

/**
 * Busca uma página de cupons com busca, filtro de situação e ordenação.
 */
export function listarCupons(
  parametros: ParametrosListagem<OrdenacaoCupom, FiltroCupom>,
): Promise<ResultadoPaginado<Cupom>> {
  const query = montarQueryString({
    page: parametros.pagina,
    pageSize: parametros.tamanhoPagina,
    search: parametros.busca,
    situacao: parametros.filtro && parametros.filtro !== "todos" ? parametros.filtro : null,
    sortBy: parametros.ordenacao.campo,
    sortDirection: parametros.ordenacao.direcao,
  });

  return getJson<ResultadoPaginado<Cupom>>(`/api/cupons${query}`);
}

/**
 * Busca uma página do histórico de utilização do cupom.
 */
export function listarUtilizacoesCupom(id: string, pagina: number): Promise<ResultadoPaginado<UtilizacaoCupom>> {
  return getJson<ResultadoPaginado<UtilizacaoCupom>>(
    `/api/cupons/${encodeURIComponent(id)}/utilizacoes${montarQueryString({ page: pagina, pageSize: 20 })}`,
  );
}

/**
 * Cadastra um cupom. A API valida o código e as regras de desconto.
 */
export function cadastrarCupom(request: CupomRequest): Promise<Cupom> {
  return postJson<CupomRequest, Cupom>("/api/cupons", request);
}

/**
 * Edita um cupom. Após o primeiro uso, a API bloqueia a troca de tipo e valor.
 */
export function editarCupom(id: string, request: CupomRequest): Promise<Cupom> {
  return putJson<CupomRequest, Cupom>(`/api/cupons/${encodeURIComponent(id)}`, request);
}

/**
 * Ativa ou desativa um cupom.
 */
export function alterarStatusCupom(id: string, ativo: boolean): Promise<Cupom> {
  return patchJson<{ ativo: boolean }, Cupom>(`/api/cupons/${encodeURIComponent(id)}/status`, { ativo });
}
