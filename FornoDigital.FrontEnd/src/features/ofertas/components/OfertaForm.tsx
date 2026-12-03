import { useState, type FormEvent } from "react";
import type { Produto } from "../../produtos/types/produto";
import { formatCurrency } from "../../../shared/utils/formatCurrency";
import { deCampoDataHora, paraCampoDataHora } from "../../../shared/utils/dataHora";
import { notificar } from "../../../shared/utils/notificacoes";
import type { Oferta, OfertaRequest } from "../types/oferta";

interface OfertaFormProps {
  oferta: Oferta | null;
  produtos: Produto[];
  salvando: boolean;
  onSalvar: (request: OfertaRequest) => Promise<void>;
  onCancelar: () => void;
}

function numeroOuNulo(texto: string): number | null {
  return texto.trim() === "" ? null : Number(texto);
}

/**
 * Formulário de cadastro e edição de oferta do dia. O produto não muda na edição;
 * depois da primeira venda, preço e início ficam bloqueados (a API confirma).
 */
export function OfertaForm({ oferta, produtos, salvando, onSalvar, onCancelar }: OfertaFormProps) {
  const vendida = (oferta?.quantidadeVendida ?? 0) > 0;
  const [titulo, setTitulo] = useState(oferta?.titulo ?? "");
  const [descricao, setDescricao] = useState(oferta?.descricao ?? "");
  const [produtoId, setProdutoId] = useState(oferta?.produtoId ?? "");
  const [preco, setPreco] = useState(oferta ? String(oferta.precoPromocional) : "");
  const [inicio, setInicio] = useState(paraCampoDataHora(oferta?.inicioUtc ?? new Date().toISOString()));
  const [fim, setFim] = useState(paraCampoDataHora(oferta?.fimUtc));
  const [limite, setLimite] = useState(oferta?.quantidadeLimite?.toString() ?? "");
  const [limiteCliente, setLimiteCliente] = useState(oferta?.limitePorCliente?.toString() ?? "");

  const produto = produtos.find((item) => item.id === produtoId);

  async function enviar(evento: FormEvent<HTMLFormElement>) {
    evento.preventDefault();

    const inicioUtc = deCampoDataHora(inicio);
    const fimUtc = deCampoDataHora(fim);

    if (!titulo.trim() || !produtoId || !preco || !inicioUtc || !fimUtc) {
      void notificar("warning", "Preencha título, produto, preço promocional, início e encerramento.");
      return;
    }

    try {
      await onSalvar({
        titulo: titulo.trim(),
        descricao: descricao.trim() || null,
        produtoId: oferta ? null : produtoId,
        precoPromocional: Number(preco),
        inicio: inicioUtc,
        fim: fimUtc,
        quantidadeLimite: numeroOuNulo(limite),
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
          Título <span aria-hidden="true">*</span>
          <input value={titulo} maxLength={100} onChange={(evento) => setTitulo(evento.target.value)} />
        </label>

        <label className="client-form-field">
          Produto <span aria-hidden="true">*</span>
          <select value={produtoId} disabled={oferta !== null} onChange={(evento) => setProdutoId(evento.target.value)}>
            <option value="">Selecione</option>
            {produtos.map((item) => (
              <option key={item.id} value={item.id}>
                {item.nome} — {formatCurrency(item.preco)}
              </option>
            ))}
          </select>
        </label>

        <label className="client-form-field">
          Preço promocional <span aria-hidden="true">*</span>
          <input
            type="number"
            min="0.01"
            step="0.01"
            value={preco}
            disabled={vendida}
            onChange={(evento) => setPreco(evento.target.value)}
          />
          {produto && (
            <span className="client-field-optional">Preço atual do produto: {formatCurrency(produto.preco)}</span>
          )}
        </label>

        <label className="client-form-field">
          Início <span aria-hidden="true">*</span>
          <input type="datetime-local" value={inicio} disabled={vendida} onChange={(evento) => setInicio(evento.target.value)} />
        </label>

        <label className="client-form-field">
          Encerramento <span aria-hidden="true">*</span>
          <input type="datetime-local" value={fim} onChange={(evento) => setFim(evento.target.value)} />
        </label>

        <label className="client-form-field">
          Quantidade promocional <span className="client-field-optional">(opcional)</span>
          <input type="number" min="0.001" step="any" value={limite} onChange={(evento) => setLimite(evento.target.value)} />
        </label>

        <label className="client-form-field">
          Limite por cliente <span className="client-field-optional">(exige cliente na venda)</span>
          <input
            type="number"
            min="0.001"
            step="any"
            value={limiteCliente}
            onChange={(evento) => setLimiteCliente(evento.target.value)}
          />
        </label>

        <label className="client-form-field client-form-field-wide">
          Descrição <span className="client-field-optional">(opcional)</span>
          <input value={descricao} maxLength={300} onChange={(evento) => setDescricao(evento.target.value)} />
        </label>
      </div>

      {vendida && (
        <p className="client-form-intro">
          Esta oferta já foi usada em vendas: o preço promocional e o início não podem mudar.
        </p>
      )}

      <div className="client-form-actions">
        <button className="client-secondary-button" type="button" onClick={onCancelar} disabled={salvando}>
          Cancelar
        </button>
        <button className="client-primary-button" type="submit" disabled={salvando}>
          {salvando ? "Salvando..." : "Salvar oferta"}
        </button>
      </div>
    </form>
  );
}
