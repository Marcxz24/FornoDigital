import type {
  FiltroOferta,
  Oferta,
  OfertaRequest,
  OrdenacaoOferta,
} from "../../features/ofertas/types/oferta";
import type {
  ParametrosListagem,
  ResultadoPaginado,
} from "../../shared/types/paginacao";
import { montarQueryString } from "../../shared/utils/paginacao";
import { getJson, patchJson, postJson, putJson } from "./httpClient";

/**
 * Busca uma página de ofertas com busca, filtro de situação e ordenação.
 */
export function listarOfertas(
  parametros: ParametrosListagem<OrdenacaoOferta, FiltroOferta>,
): Promise<ResultadoPaginado<Oferta>> {
  const query = montarQueryString({
    page: parametros.pagina,
    pageSize: parametros.tamanhoPagina,
    search: parametros.busca,
    situacao: parametros.filtro && parametros.filtro !== "todas" ? parametros.filtro : null,
    sortBy: parametros.ordenacao.campo,
    sortDirection: parametros.ordenacao.direcao,
  });

  return getJson<ResultadoPaginado<Oferta>>(`/api/ofertas${query}`);
}

/**
 * Ofertas ativas agora, usadas para destacar produtos no caixa.
 */
export function listarOfertasVigentes(): Promise<Oferta[]> {
  return getJson<Oferta[]>("/api/ofertas/vigentes");
}

/**
 * Cadastra uma oferta. A API compara o preço promocional com o preço atual do produto.
 */
export function cadastrarOferta(request: OfertaRequest): Promise<Oferta> {
  return postJson<OfertaRequest, Oferta>("/api/ofertas", request);
}

/**
 * Edita uma oferta. Após a primeira venda, a API bloqueia a troca do preço e do início.
 */
export function editarOferta(id: string, request: OfertaRequest): Promise<Oferta> {
  return putJson<OfertaRequest, Oferta>(`/api/ofertas/${encodeURIComponent(id)}`, request);
}

/**
 * Cancela uma oferta: ela deixa de ser aplicada nas próximas vendas.
 */
export function cancelarOferta(id: string): Promise<Oferta> {
  return patchJson<Record<string, never>, Oferta>(`/api/ofertas/${encodeURIComponent(id)}/cancelar`, {});
}
