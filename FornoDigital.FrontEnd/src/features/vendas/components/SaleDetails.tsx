import { useEffect, useState } from "react";
import { EmptyState } from "../../../shared/components/EmptyState";
import { formatCurrency } from "../../../shared/utils/formatCurrency";
import type { Venda } from "../types/venda";
import { formatFormaPagamento } from "../../../shared/utils/formaPagamento";
import { useAutenticacao } from "../../autenticacao/hooks/useAutenticacao";
import { obterEntregaDaVenda } from "../../../infrastructure/api/entregasApi";
import {
  STATUS_ENTREGA,
  codigoCurtoVenda,
  type Entrega,
} from "../../entregas/types/entrega";

interface SaleDetailsProps {
  venda: Venda | null;
}

interface EstadoEntrega {
  vendaId: string | null;
  entrega: Entrega | null;
}

const formatarPontos = new Intl.NumberFormat("pt-BR");

/**
 * Detalhes da venda selecionada: itens (com ofertas), origem de cada desconto,
 * pontos de fidelidade e a entrega, quando houver.
 */
export function SaleDetails({ venda }: SaleDetailsProps) {
  const { possuiPermissao } = useAutenticacao();
  const podeVerEntrega = possuiPermissao("ConsultarEntregas");
  const [estadoEntrega, setEstadoEntrega] = useState<EstadoEntrega>({ vendaId: null, entrega: null });
  const vendaId = venda?.id ?? null;

  useEffect(() => {
    if (!vendaId || !podeVerEntrega) {
      return;
    }

    let ativo = true;

    obterEntregaDaVenda(vendaId).then(
      (entrega) => {
        if (ativo) {
          setEstadoEntrega({ vendaId, entrega });
        }
      },
      () => {
        if (ativo) {
          setEstadoEntrega({ vendaId, entrega: null });
        }
      },
    );

    return () => {
      ativo = false;
    };
  }, [vendaId, podeVerEntrega]);

  const entrega = estadoEntrega.vendaId === vendaId ? estadoEntrega.entrega : null;

  return (
    <section
      className="panel sale-details-panel"
      aria-labelledby="sale-details-title"
    >
      <div className="panel-heading">
        <div>
          <p className="eyebrow">
            Composição{venda ? ` · Venda ${codigoCurtoVenda(venda.id)}` : ""}
          </p>
          <h2 id="sale-details-title">Itens da venda</h2>
        </div>
      </div>

      {venda === null ? (
        <EmptyState message="Selecione uma venda para consultar os itens." />
      ) : (
        <>
          <div className="sale-items-table-wrapper">
            <table className="sale-items-table">
              <thead>
                <tr>
                  <th scope="col">Produto</th>
                  <th scope="col">Quantidade</th>
                  <th scope="col">Preço unitário</th>
                  <th scope="col">Subtotal</th>
                </tr>
              </thead>
              <tbody>
                {venda.itens.map((item) => (
                  <tr key={item.id}>
                    <th scope="row">
                      {item.nomeProduto}
                      {item.ofertaId && <span className="pos-offer-badge">Oferta</span>}
                    </th>
                    <td>{item.quantidade}</td>
                    <td>
                      {item.precoOriginal !== null && (
                        <s className="sale-original-price">{formatCurrency(item.precoOriginal)}</s>
                      )}{" "}
                      {formatCurrency(item.precoUnitario)}
                    </td>
                    <td>{formatCurrency(item.subtotal)}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>

          <dl className="sale-totals">
            {venda.descontoOfertas > 0 && (
              <div>
                <dt>Economia com ofertas</dt>
                <dd>{formatCurrency(venda.descontoOfertas)}</dd>
              </div>
            )}
            <div>
              <dt>Subtotal</dt>
              <dd>{formatCurrency(venda.subtotal)}</dd>
            </div>
            {venda.descontoCupom > 0 && (
              <div>
                <dt>Cupom {venda.codigoCupom}</dt>
                <dd>− {formatCurrency(venda.descontoCupom)}</dd>
              </div>
            )}
            {venda.descontoManual > 0 && (
              <div>
                <dt>Desconto manual</dt>
                <dd>− {formatCurrency(venda.descontoManual)}</dd>
              </div>
            )}
            {venda.descontoPontos > 0 && (
              <div>
                <dt>Pontos ({formatarPontos.format(venda.pontosResgatados)})</dt>
                <dd>− {formatCurrency(venda.descontoPontos)}</dd>
              </div>
            )}
            <div>
              <dt>Pagamento</dt>
              <dd>{formatFormaPagamento(venda.formaPagamento)}</dd>
            </div>
            {venda.pontosGanhos > 0 && (
              <div>
                <dt>Pontos ganhos</dt>
                <dd>{formatarPontos.format(venda.pontosGanhos)}</dd>
              </div>
            )}
            <div className="sale-total">
              <dt>Total</dt>
              <dd>{formatCurrency(venda.total)}</dd>
            </div>
          </dl>

          {entrega && (
            <div className="sale-delivery-info">
              <p className="eyebrow">Entrega · {STATUS_ENTREGA[entrega.status]}</p>
              <p>
                {entrega.rua}, {entrega.numero}
                {entrega.complemento ? ` – ${entrega.complemento}` : ""} · {entrega.bairro} · {entrega.cidade}
              </p>
              <p className="data-grid-cell-muted">
                Contato: {entrega.telefoneContato}
                {entrega.nomeEntregador ? ` · Entregador: ${entrega.nomeEntregador}` : " · Sem entregador"}
              </p>
            </div>
          )}
        </>
      )}
    </section>
  );
}