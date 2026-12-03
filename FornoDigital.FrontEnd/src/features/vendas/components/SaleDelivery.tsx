import type { Entregador } from "../../entregas/types/entrega";
import type { DadosEntregaFormulario } from "../utils/entregaFormulario";

interface SaleDeliveryProps {
  ativa: boolean;
  onAtivaChange: (ativa: boolean) => void;
  dados: DadosEntregaFormulario;
  onChange: (dados: DadosEntregaFormulario) => void;
  /** Entregadores ativos; vazio quando a sessão não pode consultá-los. */
  entregadores: Entregador[];
  /** Preenche o endereço com o cadastro do cliente selecionado. */
  onUsarEnderecoCliente?: () => void;
  desabilitado: boolean;
}

/**
 * Seção "Entrega" do caixa. O endereço informado aqui é copiado para a entrega
 * e não altera o cadastro do cliente.
 */
export function SaleDelivery({
  ativa,
  onAtivaChange,
  dados,
  onChange,
  entregadores,
  onUsarEnderecoCliente,
  desabilitado,
}: SaleDeliveryProps) {
  function campo(nome: keyof DadosEntregaFormulario) {
    return {
      value: dados[nome],
      onChange: (evento: { target: { value: string } }) =>
        onChange({ ...dados, [nome]: evento.target.value }),
      disabled: desabilitado,
    };
  }

  return (
    <section className="sale-delivery" aria-labelledby="sale-delivery-title">
      <div className="sale-delivery-heading">
        <div>
          <p className="eyebrow">Entrega</p>
          <h2 id="sale-delivery-title">Entregar este pedido?</h2>
        </div>

        <label className="sale-delivery-toggle">
          <input
            type="checkbox"
            checked={ativa}
            onChange={(evento) => onAtivaChange(evento.target.checked)}
            disabled={desabilitado}
          />
          Venda para entrega
        </label>
      </div>

      {ativa && (
        <>
          {onUsarEnderecoCliente && (
            <button
              className="sale-secondary-button sale-delivery-fill"
              type="button"
              onClick={onUsarEnderecoCliente}
              disabled={desabilitado}
            >
              Usar endereço do cliente
            </button>
          )}

          <div className="sale-delivery-grid">
            <label className="sale-summary-field">
              Rua *
              <input maxLength={150} autoComplete="address-line1" {...campo("rua")} />
            </label>
            <label className="sale-summary-field">
              Número *
              <input maxLength={20} {...campo("numero")} />
            </label>
            <label className="sale-summary-field">
              Complemento
              <input maxLength={100} autoComplete="address-line2" {...campo("complemento")} />
            </label>
            <label className="sale-summary-field">
              Bairro *
              <input maxLength={100} {...campo("bairro")} />
            </label>
            <label className="sale-summary-field">
              Cidade *
              <input maxLength={100} autoComplete="address-level2" {...campo("cidade")} />
            </label>
            <label className="sale-summary-field">
              CEP
              <input maxLength={9} inputMode="numeric" autoComplete="postal-code" {...campo("cep")} />
            </label>
            <label className="sale-summary-field">
              Telefone para contato *
              <input maxLength={20} type="tel" inputMode="tel" {...campo("telefoneContato")} />
            </label>
            <label className="sale-summary-field">
              Ponto de referência
              <input maxLength={200} {...campo("referencia")} />
            </label>
            {entregadores.length > 0 && (
              <label className="sale-summary-field">
                Entregador
                <select {...campo("entregadorId")}>
                  <option value="">Definir depois</option>
                  {entregadores.map((entregador) => (
                    <option key={entregador.id} value={entregador.id}>
                      {entregador.nome}
                    </option>
                  ))}
                </select>
              </label>
            )}
            <label className="sale-summary-field sale-delivery-wide">
              Observações
              <textarea maxLength={500} rows={2} {...campo("observacoes")} />
            </label>
          </div>
        </>
      )}
    </section>
  );
}
