import { useState, type FormEvent } from "react";
import { deCampoDataHora, paraCampoDataHora } from "../../../shared/utils/dataHora";
import { notificar } from "../../../shared/utils/notificacoes";
import type { Cupom, CupomRequest, TipoDescontoCupom } from "../types/cupom";

interface CupomFormProps {
  cupom: Cupom | null;
  salvando: boolean;
  onSalvar: (request: CupomRequest) => Promise<void>;
  onCancelar: () => void;
}

function numeroOuNulo(texto: string): number | null {
  return texto.trim() === "" ? null : Number(texto);
}

/**
 * Formulário de cupom. O código não muda depois de cadastrado; após o primeiro uso,
 * tipo, valor e desconto máximo ficam bloqueados (a API confirma).
 */
export function CupomForm({ cupom, salvando, onSalvar, onCancelar }: CupomFormProps) {
  const usado = (cupom?.quantidadeUtilizada ?? 0) > 0;
  const [codigo, setCodigo] = useState(cupom?.codigo ?? "");
  const [descricao, setDescricao] = useState(cupom?.descricao ?? "");
  const [tipo, setTipo] = useState<TipoDescontoCupom>(cupom?.tipo ?? 2);
  const [valor, setValor] = useState(cupom ? String(cupom.valor) : "");
  const [minimo, setMinimo] = useState(cupom?.valorMinimoCompra?.toString() ?? "");
  const [maximo, setMaximo] = useState(cupom?.descontoMaximo?.toString() ?? "");
  const [inicio, setInicio] = useState(paraCampoDataHora(cupom?.inicioUtc ?? new Date().toISOString()));
  const [fim, setFim] = useState(paraCampoDataHora(cupom?.fimUtc));
  const [limite, setLimite] = useState(cupom?.limiteUtilizacoes?.toString() ?? "");
  const [limiteCliente, setLimiteCliente] = useState(cupom?.limitePorCliente?.toString() ?? "");

  async function enviar(evento: FormEvent<HTMLFormElement>) {
    evento.preventDefault();

    const inicioUtc = deCampoDataHora(inicio);
    const fimUtc = deCampoDataHora(fim);

    if ((!cupom && !codigo.trim()) || !descricao.trim() || !valor || !inicioUtc || !fimUtc) {
      void notificar("warning", "Preencha código, descrição, valor, início e fim da validade.");
      return;
    }

    try {
      await onSalvar({
        codigo: cupom ? null : codigo.trim(),
        descricao: descricao.trim(),
        tipo,
        valor: Number(valor),
        valorMinimoCompra: numeroOuNulo(minimo),
        descontoMaximo: tipo === 2 ? numeroOuNulo(maximo) : null,
        inicio: inicioUtc,
        fim: fimUtc,
        limiteUtilizacoes: numeroOuNulo(limite),
        limitePorCliente: numeroOuNulo(limiteCliente),
      });
    } catch {
      // A página exibe a falha com SweetAlert2 e mantém o formulário preenchido.
    }
  }

  return (
    <form className="client-form" onSubmit={(evento) => void enviar(evento)} noValidate>
      <div className="client-form-grid">
        <label className="client-form-field">
          Código <span aria-hidden="true">*</span>
          <input
            value={codigo}
            maxLength={30}
            disabled={cupom !== null}
            onChange={(evento) => setCodigo(evento.target.value.toUpperCase())}
            placeholder="Ex.: NATAL10"
          />
          <span className="client-field-optional">Letras sem acento, números, hífen e sublinhado.</span>
        </label>

        <label className="client-form-field">
          Descrição <span aria-hidden="true">*</span>
          <input value={descricao} maxLength={150} onChange={(evento) => setDescricao(evento.target.value)} />
        </label>

        <label className="client-form-field">
          Tipo de desconto
          <select
            value={tipo}
            disabled={usado}
            onChange={(evento) => setTipo(Number(evento.target.value) as TipoDescontoCupom)}
          >
            <option value={2}>Percentual (%)</option>
            <option value={1}>Valor fixo (R$)</option>
          </select>
        </label>

        <label className="client-form-field">
          {tipo === 2 ? "Percentual (%)" : "Valor (R$)"} <span aria-hidden="true">*</span>
          <input
            type="number"
            min="0.01"
            step="0.01"
            max={tipo === 2 ? 100 : undefined}
            value={valor}
            disabled={usado}
            onChange={(evento) => setValor(evento.target.value)}
          />
        </label>

        {tipo === 2 && (
          <label className="client-form-field">
            Desconto máximo (R$) <span className="client-field-optional">(opcional)</span>
            <input
              type="number"
              min="0.01"
              step="0.01"
              value={maximo}
              disabled={usado}
              onChange={(evento) => setMaximo(evento.target.value)}
            />
          </label>
        )}

        <label className="client-form-field">
          Compra mínima (R$) <span className="client-field-optional">(opcional)</span>
          <input type="number" min="0.01" step="0.01" value={minimo} onChange={(evento) => setMinimo(evento.target.value)} />
        </label>

        <label className="client-form-field">
          Início da validade <span aria-hidden="true">*</span>
          <input type="datetime-local" value={inicio} onChange={(evento) => setInicio(evento.target.value)} />
        </label>

        <label className="client-form-field">
          Fim da validade <span aria-hidden="true">*</span>
          <input type="datetime-local" value={fim} onChange={(evento) => setFim(evento.target.value)} />
        </label>

        <label className="client-form-field">
          Limite total de usos <span className="client-field-optional">(opcional)</span>
          <input type="number" min="1" step="1" value={limite} onChange={(evento) => setLimite(evento.target.value)} />
        </label>

        <label className="client-form-field">
          Limite por cliente <span className="client-field-optional">(exige cliente na venda)</span>
          <input
            type="number"
            min="1"
            step="1"
            value={limiteCliente}
            onChange={(evento) => setLimiteCliente(evento.target.value)}
          />
        </label>
      </div>

      {usado && (
        <p className="client-form-intro">
          Este cupom já foi usado: tipo, valor e desconto máximo não podem mudar.
        </p>
      )}

      <div className="client-form-actions">
        <button className="client-secondary-button" type="button" onClick={onCancelar} disabled={salvando}>
          Cancelar
        </button>
        <button className="client-primary-button" type="submit" disabled={salvando}>
          {salvando ? "Salvando..." : "Salvar cupom"}
        </button>
      </div>
    </form>
  );
}
