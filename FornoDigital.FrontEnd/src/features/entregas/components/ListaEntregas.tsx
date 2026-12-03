import { CabecalhoOrdenavel } from "../../../shared/components/CabecalhoOrdenavel";
import { EmptyState } from "../../../shared/components/EmptyState";
import { ErrorState } from "../../../shared/components/ErrorState";
import { LoadingState } from "../../../shared/components/LoadingState";
import { Paginacao } from "../../../shared/components/Paginacao";
import type { Ordenacao } from "../../../shared/types/paginacao";
import { formatCurrency } from "../../../shared/utils/formatCurrency";
import { formatDate } from "../../../shared/utils/formatDate";
import {
  STATUS_ENTREGA,
  codigoCurtoVenda,
  type Entrega,
  type Entregador,
  type OrdenacaoEntrega,
  type StatusEntrega,
} from "../types/entrega";

interface ListaEntregasProps {
  entregas: Entrega[];
  entregadores: Entregador[];
  totalRegistros: number;
  pagina: number;
  totalPaginas: number;
  tamanhoPagina: number;
  possuiDados: boolean;
  carregando: boolean;
  erro: string | null;
  ordenacao: Ordenacao<OrdenacaoEntrega>;
  filtrosAplicados: boolean;
  processandoId: string | null;
  onOrdenar: (campo: OrdenacaoEntrega) => void;
  onMudarPagina: (pagina: number) => void;
  onRecarregar: () => void;
  /** Ações; ausentes quando a sessão só pode consultar. */
  onAtribuir?: (entrega: Entrega, entregadorId: string) => void;
  onAlterarStatus?: (entrega: Entrega, status: StatusEntrega) => void;
}

const VARIANTE_STATUS: Record<StatusEntrega, string> = {
  1: "alerta",
  2: "neutro",
  3: "ativo",
  4: "inativo",
};

/**
 * Grid paginada de entregas com as ações permitidas para cada status.
 */
export function ListaEntregas({
  entregas,
  entregadores,
  totalRegistros,
  pagina,
  totalPaginas,
  tamanhoPagina,
  possuiDados,
  carregando,
  erro,
  ordenacao,
  filtrosAplicados,
  processandoId,
  onOrdenar,
  onMudarPagina,
  onRecarregar,
  onAtribuir,
  onAlterarStatus,
}: ListaEntregasProps) {
  const possuiAcoes = Boolean(onAtribuir || onAlterarStatus);

  if (erro) {
    return (
      <div>
        <ErrorState message={erro} />
        <button className="client-secondary-button" type="button" onClick={onRecarregar}>
          Tentar novamente
        </button>
      </div>
    );
  }

  if (!possuiDados) {
    return <LoadingState message="Carregando entregas..." />;
  }

  if (totalRegistros === 0 && !carregando) {
    return (
      <EmptyState
        message={
          filtrosAplicados
            ? "Nenhuma entrega encontrada com os filtros aplicados."
            : "Nenhuma entrega registrada. As entregas são criadas ao registrar uma venda para entrega."
        }
      />
    );
  }

  return (
    <>
      <div className="data-grid-wrapper" aria-busy={carregando}>
        <table className="data-grid">
          <caption className="sr-only">
            Entregas, página {pagina} de {totalPaginas}
          </caption>
          <thead>
            <tr>
              <CabecalhoOrdenavel campo="dataCriacao" rotulo="Venda" ordenacao={ordenacao} onOrdenar={onOrdenar} />
              <th scope="col">Cliente</th>
              <CabecalhoOrdenavel campo="bairro" rotulo="Endereço" ordenacao={ordenacao} onOrdenar={onOrdenar} />
              <th scope="col">Entregador</th>
              <CabecalhoOrdenavel campo="status" rotulo="Status" ordenacao={ordenacao} onOrdenar={onOrdenar} />
              {possuiAcoes && (
                <th scope="col" className="data-grid-actions-column">
                  Ações
                </th>
              )}
            </tr>
          </thead>
          <tbody>
            {entregas.map((entrega) => {
              const emAberto = entrega.status === 1 || entrega.status === 2;
              const ocupada = processandoId === entrega.id;

              return (
                <tr key={entrega.id}>
                  <td className="data-grid-cell-nowrap">
                    <span className="data-grid-cell-primary">{codigoCurtoVenda(entrega.vendaId)}</span>
                    <span className="data-grid-cell-secondary">
                      {formatDate(entrega.dataCriacao)} · {formatCurrency(entrega.totalVenda)}
                    </span>
                  </td>
                  <td>
                    {entrega.nomeCliente ?? <span className="data-grid-cell-muted">Cliente avulso</span>}
                    <span className="data-grid-cell-secondary">{entrega.telefoneContato}</span>
                  </td>
                  <td>
                    {entrega.rua}, {entrega.numero}
                    {entrega.complemento ? ` – ${entrega.complemento}` : ""}
                    <span className="data-grid-cell-secondary">
                      {entrega.bairro} · {entrega.cidade}
                      {entrega.referencia ? ` · Ref.: ${entrega.referencia}` : ""}
                    </span>
                    {entrega.observacoes && (
                      <span className="data-grid-cell-secondary">Obs.: {entrega.observacoes}</span>
                    )}
                  </td>
                  <td>
                    {onAtribuir && emAberto ? (
                      <select
                        className="delivery-courier-select"
                        value={entrega.entregadorId ?? ""}
                        disabled={ocupada}
                        aria-label={`Entregador da venda ${codigoCurtoVenda(entrega.vendaId)}`}
                        onChange={(evento) => {
                          if (evento.target.value) {
                            onAtribuir(entrega, evento.target.value);
                          }
                        }}
                      >
                        <option value="" disabled>
                          Selecione
                        </option>
                        {entregadores
                          .filter((entregador) => entregador.ativo || entregador.id === entrega.entregadorId)
                          .map((entregador) => (
                            <option key={entregador.id} value={entregador.id}>
                              {entregador.nome}
                            </option>
                          ))}
                      </select>
                    ) : (
                      entrega.nomeEntregador ?? <span className="data-grid-cell-muted">Não definido</span>
                    )}
                  </td>
                  <td className="data-grid-cell-nowrap">
                    <span className={`employee-status employee-status-${VARIANTE_STATUS[entrega.status]}`}>
                      {STATUS_ENTREGA[entrega.status]}
                    </span>
                    {entrega.status === 4 && entrega.motivoCancelamento && (
                      <span className="data-grid-cell-secondary">{entrega.motivoCancelamento}</span>
                    )}
                    {entrega.status === 3 && entrega.dataConclusao && (
                      <span className="data-grid-cell-secondary">{formatDate(entrega.dataConclusao)}</span>
                    )}
                  </td>
                  {possuiAcoes && (
                    <td className="data-grid-actions-column">
                      {onAlterarStatus && emAberto && (
                        <div className="data-grid-actions">
                          {entrega.status === 1 && (
                            <button
                              className="client-secondary-button delivery-action"
                              type="button"
                              disabled={ocupada || entrega.entregadorId === null}
                              title={entrega.entregadorId === null ? "Defina o entregador antes de iniciar" : "Marcar saída para entrega"}
                              onClick={() => onAlterarStatus(entrega, 2)}
                            >
                              Iniciar
                            </button>
                          )}
                          {entrega.status === 2 && (
                            <button
                              className="client-primary-button delivery-action"
                              type="button"
                              disabled={ocupada}
                              onClick={() => onAlterarStatus(entrega, 3)}
                            >
                              Concluir
                            </button>
                          )}
                          <button
                            className="client-icon-button client-icon-button-danger"
                            type="button"
                            disabled={ocupada}
                            aria-label={`Cancelar entrega da venda ${codigoCurtoVenda(entrega.vendaId)}`}
                            title="Cancelar entrega"
                            onClick={() => onAlterarStatus(entrega, 4)}
                          >
                            <svg viewBox="0 0 24 24" aria-hidden="true">
                              <path d="M6 6l12 12M18 6 6 18" />
                            </svg>
                          </button>
                        </div>
                      )}
                    </td>
                  )}
                </tr>
              );
            })}
          </tbody>
        </table>
      </div>

      <Paginacao
        pagina={pagina}
        totalPaginas={totalPaginas}
        totalRegistros={totalRegistros}
        tamanhoPagina={tamanhoPagina}
        desabilitada={carregando}
        onMudarPagina={onMudarPagina}
      />
    </>
  );
}
