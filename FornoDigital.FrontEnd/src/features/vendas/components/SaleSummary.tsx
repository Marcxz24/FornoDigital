import type { Cliente } from "../../clientes/types/cliente";
import { formatCurrency } from "../../../shared/utils/formatCurrency";
import type { FormaPagamentoCodigo, PrecificacaoVenda } from "../types/venda";
import { opcoesFormaPagamento } from "../../../shared/utils/formaPagamento";

interface SaleSummaryProps {
  clientes: Cliente[];
  clientesLoading: boolean;
  clientesError: string | null;
  clienteId: string;
  onClienteChange: (clienteId: string) => void;
  desconto: string;
  onDescontoChange: (desconto: string) => void;
  codigoCupom: string;
  onCodigoCupomChange: (codigo: string) => void;
  pontos: string;
  onPontosChange: (pontos: string) => void;
  quantidadeItens: number;
  /** Valores calculados pela API (fonte única dos valores exibidos). */
  precificacao: PrecificacaoVenda | null;
  calculando: boolean;
  erroCalculo: string | null;
  registrando: boolean;
  submitDesabilitado: boolean;
  onCancel: () => void;
  formaPagamento: FormaPagamentoCodigo | "";
  onFormaPagamentoChange: (forma: FormaPagamentoCodigo | "") => void;
}

const quantityFormatter = new Intl.NumberFormat("pt-BR", {
  maximumFractionDigits: 3,
});

const formatarPontos = new Intl.NumberFormat("pt-BR");

/**
 * Resumo do caixa: cliente, cupom, pontos, desconto manual, pagamento e totais.
 * Todos os valores exibidos vêm do cálculo da API.
 */
export function SaleSummary({
  clientes,
  clientesLoading,
  clientesError,
  clienteId,
  onClienteChange,
  desconto,
  onDescontoChange,
  codigoCupom,
  onCodigoCupomChange,
  pontos,
  onPontosChange,
  quantidadeItens,
  precificacao,
  calculando,
  erroCalculo,
  registrando,
  submitDesabilitado,
  onCancel,
  formaPagamento,
  onFormaPagamentoChange,
}: SaleSummaryProps) {
  const clienteSelecionado = clienteId !== "";

  return (
    <aside className="panel sale-summary-panel" aria-labelledby="sale-summary-title">
      <div className="panel-heading">
        <div>
          <p className="eyebrow">Conferência</p>
          <h2 id="sale-summary-title">Resumo da venda</h2>
        </div>
      </div>

      <div className="sale-summary-content">
        <label className="sale-summary-field" htmlFor="sale-client">
          Cliente <span className="sale-form-optional">(opcional)</span>
          <select
            id="sale-client"
            value={clienteId}
            onChange={(event) => onClienteChange(event.target.value)}
            disabled={clientesLoading || clientesError !== null}
          >
            <option value="">Cliente avulso</option>
            {clientes.map((cliente) => (
              <option key={cliente.id} value={cliente.id}>
                {cliente.nome}
              </option>
            ))}
          </select>
        </label>

        {clientesLoading && (
          <p className="sale-form-note">Carregando clientes...</p>
        )}

        {clientesError && (
          <p className="sale-form-note" role="status">
            Não foi possível carregar clientes. A venda poderá ser registrada
            como cliente avulso.
          </p>
        )}

        <label className="sale-summary-field" htmlFor="sale-coupon">
          Cupom de desconto <span className="sale-form-optional">(opcional)</span>
          <input
            id="sale-coupon"
            type="text"
            maxLength={30}
            autoComplete="off"
            value={codigoCupom}
            onChange={(event) => onCodigoCupomChange(event.target.value.toUpperCase())}
            placeholder="Ex.: NATAL10"
          />
        </label>

        {precificacao?.mensagemCupom && codigoCupom.trim() && (
          <p className="sale-form-note sale-form-note-warning" role="status">
            {precificacao.mensagemCupom}
          </p>
        )}

        {precificacao?.codigoCupom && (
          <p className="sale-form-note sale-form-note-success" role="status">
            Cupom {precificacao.codigoCupom} aplicado.
          </p>
        )}

        {clienteSelecionado && precificacao && (
          <div className="sale-loyalty">
            <p className="sale-loyalty-balance">
              Saldo de pontos: <strong>{formatarPontos.format(precificacao.saldoPontosCliente)}</strong>
            </p>

            <label className="sale-summary-field" htmlFor="sale-points">
              Usar pontos
              <span className="sale-loyalty-input">
                <input
                  id="sale-points"
                  type="number"
                  min="0"
                  step="1"
                  value={pontos}
                  onChange={(event) => onPontosChange(event.target.value)}
                  disabled={precificacao.maximoPontosResgataveis === 0 && !pontos}
                />
                <button
                  className="sale-secondary-button"
                  type="button"
                  onClick={() => onPontosChange(String(precificacao.maximoPontosResgataveis))}
                  disabled={precificacao.maximoPontosResgataveis === 0}
                >
                  Usar máximo
                </button>
              </span>
            </label>

            <p className="sale-form-note">
              {precificacao.maximoPontosResgataveis > 0
                ? `Até ${formatarPontos.format(precificacao.maximoPontosResgataveis)} pontos nesta compra (mínimo ${formatarPontos.format(precificacao.pontosMinimosResgate)}). Cada ponto vale ${formatCurrency(precificacao.valorPorPonto)}.`
                : `O resgate exige pelo menos ${formatarPontos.format(precificacao.pontosMinimosResgate)} pontos disponíveis para esta compra.`}
            </p>

            {precificacao.mensagemPontos && (
              <p className="sale-form-note sale-form-note-warning" role="status">
                {precificacao.mensagemPontos}
              </p>
            )}
          </div>
        )}

        <label className="sale-summary-field" htmlFor="sale-discount">
          Desconto manual
          <input
            id="sale-discount"
            type="number"
            min="0"
            step="0.01"
            value={desconto}
            onChange={(event) => onDescontoChange(event.target.value)}
          />
        </label>

        <label className="sale-summary-field" htmlFor="sale-payment">
          Forma de pagamento
          <select
            id="sale-payment"
            value={formaPagamento}
            onChange={(event) =>
              onFormaPagamentoChange(
                event.target.value
                  ? (Number(event.target.value) as FormaPagamentoCodigo)
                  : "",
              )
            }
            disabled={registrando}
          >
            <option value="">Selecione</option>
            {opcoesFormaPagamento.map((opcao) => (
              <option key={opcao.valor} value={opcao.valor}>
                {opcao.rotulo}
              </option>
            ))}
          </select>
        </label>

        <dl className="sale-summary-totals" aria-busy={calculando}>
          <div>
            <dt>Itens</dt>
            <dd>{quantityFormatter.format(quantidadeItens)}</dd>
          </div>
          {precificacao && precificacao.descontoOfertas > 0 && (
            <>
              <div>
                <dt>Preço de tabela</dt>
                <dd>{formatCurrency(precificacao.subtotalSemOfertas)}</dd>
              </div>
              <div className="sale-summary-discount">
                <dt>Ofertas do dia</dt>
                <dd>− {formatCurrency(precificacao.descontoOfertas)}</dd>
              </div>
            </>
          )}
          <div>
            <dt>Subtotal</dt>
            <dd>{precificacao ? formatCurrency(precificacao.subtotal) : "—"}</dd>
          </div>
          {precificacao && precificacao.descontoCupom > 0 && (
            <div className="sale-summary-discount">
              <dt>Cupom {precificacao.codigoCupom}</dt>
              <dd>− {formatCurrency(precificacao.descontoCupom)}</dd>
            </div>
          )}
          {precificacao && precificacao.descontoManual > 0 && (
            <div className="sale-summary-discount">
              <dt>Desconto manual</dt>
              <dd>− {formatCurrency(precificacao.descontoManual)}</dd>
            </div>
          )}
          {precificacao && precificacao.descontoPontos > 0 && (
            <div className="sale-summary-discount">
              <dt>Pontos ({formatarPontos.format(precificacao.pontosResgatados)})</dt>
              <dd>− {formatCurrency(precificacao.descontoPontos)}</dd>
            </div>
          )}
          <div className="sale-summary-total">
            <dt>Total</dt>
            <dd>{precificacao ? formatCurrency(precificacao.total) : "—"}</dd>
          </div>
          {precificacao && precificacao.pontosGanhos > 0 && (
            <div>
              <dt>Pontos a ganhar</dt>
              <dd>{formatarPontos.format(precificacao.pontosGanhos)}</dd>
            </div>
          )}
        </dl>

        {erroCalculo ? (
          <p className="sale-form-note sale-form-note-warning" role="alert">
            {erroCalculo}
          </p>
        ) : (
          precificacao?.avisos.map((aviso) => (
            <p className="sale-form-note sale-form-note-warning" role="status" key={aviso}>
              {aviso}
            </p>
          ))
        )}

        <p className="sale-summary-note">
          {calculando ? "Calculando valores..." : "Valores calculados pelo sistema com os preços e promoções atuais."}
        </p>

        <div className="sale-summary-actions">
          <button
            className="sale-secondary-button"
            type="button"
            onClick={onCancel}
            disabled={registrando}
          >
            Cancelar
          </button>

          <button
            className="sale-primary-button"
            type="submit"
            disabled={registrando || submitDesabilitado}
          >
            {registrando ? "Registrando..." : "Registrar venda"}
          </button>
        </div>
      </div>
    </aside>
  );
}