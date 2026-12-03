import { useEffect, useState } from "react";
import { listarUtilizacoesCupom } from "../../../infrastructure/api/cuponsApi";
import { EmptyState } from "../../../shared/components/EmptyState";
import { ErrorState } from "../../../shared/components/ErrorState";
import { LoadingState } from "../../../shared/components/LoadingState";
import { Paginacao } from "../../../shared/components/Paginacao";
import type { ResultadoPaginado } from "../../../shared/types/paginacao";
import { formatCurrency } from "../../../shared/utils/formatCurrency";
import { formatDate } from "../../../shared/utils/formatDate";
import { codigoCurtoVenda } from "../../entregas/types/entrega";
import type { Cupom, UtilizacaoCupom } from "../types/cupom";

interface UtilizacoesCupomPainelProps {
  cupom: Cupom;
  onFechar: () => void;
}

interface Estado {
  pagina: number | null;
  dados: ResultadoPaginado<UtilizacaoCupom> | null;
  erro: string | null;
}

/**
 * Histórico de utilização de um cupom: venda, cliente, desconto e data.
 */
export function UtilizacoesCupomPainel({ cupom, onFechar }: UtilizacoesCupomPainelProps) {
  const [pagina, setPagina] = useState(1);
  const [estado, setEstado] = useState<Estado>({ pagina: null, dados: null, erro: null });

  useEffect(() => {
    let ativo = true;

    listarUtilizacoesCupom(cupom.id, pagina).then(
      (dados) => {
        if (ativo) {
          setEstado({ pagina, dados, erro: null });
        }
      },
      (error: unknown) => {
        if (ativo) {
          setEstado({
            pagina,
            dados: null,
            erro: error instanceof Error ? error.message : "Não foi possível carregar o histórico.",
          });
        }
      },
    );

    return () => {
      ativo = false;
    };
  }, [cupom.id, pagina]);

  return (
    <section className="client-form-panel" aria-labelledby="coupon-usage-title">
      <header className="client-section-heading">
        <div>
          <p className="client-eyebrow">Histórico de utilização</p>
          <h2 id="coupon-usage-title">Cupom {cupom.codigo}</h2>
          <p className="client-section-description">
            {cupom.quantidadeUtilizada} {cupom.quantidadeUtilizada === 1 ? "uso" : "usos"} ·{" "}
            {formatCurrency(cupom.totalDescontado)} em descontos
          </p>
        </div>
        <button className="client-secondary-button" type="button" onClick={onFechar}>
          Voltar
        </button>
      </header>

      {estado.erro && estado.pagina === pagina ? (
        <ErrorState message={estado.erro} />
      ) : !estado.dados ? (
        <LoadingState message="Carregando histórico..." />
      ) : estado.dados.totalCount === 0 ? (
        <EmptyState message="Este cupom ainda não foi usado." />
      ) : (
        <>
          <div className="data-grid-wrapper" aria-busy={estado.pagina !== pagina}>
            <table className="data-grid">
              <thead>
                <tr>
                  <th scope="col">Data</th>
                  <th scope="col">Venda</th>
                  <th scope="col">Cliente</th>
                  <th scope="col" className="data-grid-cell-end">
                    Desconto
                  </th>
                </tr>
              </thead>
              <tbody>
                {estado.dados.items.map((uso) => (
                  <tr key={uso.id}>
                    <td className="data-grid-cell-nowrap">{formatDate(uso.dataCriacao)}</td>
                    <td>{codigoCurtoVenda(uso.vendaId)}</td>
                    <td>{uso.nomeCliente ?? <span className="data-grid-cell-muted">Cliente avulso</span>}</td>
                    <td className="data-grid-cell-number">{formatCurrency(uso.valorDesconto)}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>

          <Paginacao
            pagina={estado.dados.page}
            totalPaginas={estado.dados.totalPages}
            totalRegistros={estado.dados.totalCount}
            tamanhoPagina={estado.dados.pageSize}
            desabilitada={estado.pagina !== pagina}
            onMudarPagina={setPagina}
          />
        </>
      )}
    </section>
  );
}
