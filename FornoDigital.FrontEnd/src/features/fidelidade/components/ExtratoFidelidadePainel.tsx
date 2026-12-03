import { useEffect, useState, type FormEvent } from "react";
import { ajustarPontos, obterExtratoFidelidade } from "../../../infrastructure/api/fidelidadeApi";
import { EmptyState } from "../../../shared/components/EmptyState";
import { ErrorState } from "../../../shared/components/ErrorState";
import { LoadingState } from "../../../shared/components/LoadingState";
import { Paginacao } from "../../../shared/components/Paginacao";
import { formatDate } from "../../../shared/utils/formatDate";
import { confirmarAcao, notificar } from "../../../shared/utils/notificacoes";
import { codigoCurtoVenda } from "../../entregas/types/entrega";
import { TIPO_MOVIMENTACAO, type ExtratoFidelidade } from "../types/fidelidade";

interface ExtratoFidelidadePainelProps {
  clienteId: string;
  podeAjustar: boolean;
  onFechar: () => void;
  /** Chamado após um ajuste, para atualizar o saldo exibido na lista. */
  onAjustado: () => void;
}

interface Estado {
  chave: string | null;
  dados: ExtratoFidelidade | null;
  erro: string | null;
}

const formatarPontos = new Intl.NumberFormat("pt-BR", { signDisplay: "exceptZero" });
const formatarSaldo = new Intl.NumberFormat("pt-BR");

/**
 * Saldo e extrato de pontos do cliente e, para quem pode, o ajuste manual com justificativa.
 */
export function ExtratoFidelidadePainel({ clienteId, podeAjustar, onFechar, onAjustado }: ExtratoFidelidadePainelProps) {
  const [pagina, setPagina] = useState(1);
  const [versao, setVersao] = useState(0);
  const [estado, setEstado] = useState<Estado>({ chave: null, dados: null, erro: null });
  const [tipoAjuste, setTipoAjuste] = useState<"credito" | "debito">("credito");
  const [pontos, setPontos] = useState("");
  const [justificativa, setJustificativa] = useState("");
  const [salvando, setSalvando] = useState(false);
  const chave = `${clienteId}|${pagina}|${versao}`;

  useEffect(() => {
    let ativo = true;

    obterExtratoFidelidade(clienteId, pagina).then(
      (dados) => {
        if (ativo) {
          setEstado({ chave, dados, erro: null });
        }
      },
      (error: unknown) => {
        if (ativo) {
          setEstado({
            chave,
            dados: null,
            erro: error instanceof Error ? error.message : "Não foi possível carregar o extrato.",
          });
        }
      },
    );

    return () => {
      ativo = false;
    };
  }, [chave, clienteId, pagina]);

  async function registrarAjuste(evento: FormEvent<HTMLFormElement>) {
    evento.preventDefault();

    const quantidade = Number(pontos);

    if (!Number.isInteger(quantidade) || quantidade <= 0) {
      void notificar("warning", "Informe uma quantidade inteira de pontos maior que zero.");
      return;
    }

    if (!justificativa.trim()) {
      void notificar("warning", "Informe a justificativa do ajuste.");
      return;
    }

    const nome = estado.dados?.cliente.nome ?? "o cliente";
    const confirmou = await confirmarAcao(
      tipoAjuste === "credito" ? "Creditar pontos?" : "Debitar pontos?",
      `${formatarSaldo.format(quantidade)} pontos serão ${tipoAjuste === "credito" ? "creditados para" : "debitados de"} ${nome}. O ajuste fica registrado no extrato com o seu usuário.`,
    );

    if (!confirmou) {
      return;
    }

    setSalvando(true);

    try {
      await ajustarPontos(clienteId, tipoAjuste === "credito" ? quantidade : -quantidade, justificativa.trim());
      void notificar("success", "Ajuste de pontos registrado.");
      setPontos("");
      setJustificativa("");
      setPagina(1);
      setVersao((atual) => atual + 1);
      onAjustado();
    } catch (error: unknown) {
      void notificar("error", error instanceof Error ? error.message : "Não foi possível ajustar os pontos.");
    } finally {
      setSalvando(false);
    }
  }

  const dados = estado.dados;

  return (
    <section className="client-form-panel loyalty-statement" aria-labelledby="loyalty-statement-title">
      <header className="client-section-heading">
        <div>
          <p className="client-eyebrow">Extrato de pontos</p>
          <h2 id="loyalty-statement-title">{dados?.cliente.nome ?? "Carregando..."}</h2>
          {dados && (
            <p className="client-section-description">
              Saldo atual: <strong>{formatarSaldo.format(dados.cliente.saldoPontos)} pontos</strong>
            </p>
          )}
        </div>

        <button className="client-secondary-button" type="button" onClick={onFechar}>
          Voltar
        </button>
      </header>

      {podeAjustar && (
        <form className="loyalty-adjust" onSubmit={(evento) => void registrarAjuste(evento)} noValidate>
          <div className="product-filter-group" aria-label="Tipo de ajuste">
            <button
              className={`product-filter-button${tipoAjuste === "credito" ? " product-filter-button-active" : ""}`}
              type="button"
              aria-pressed={tipoAjuste === "credito"}
              onClick={() => setTipoAjuste("credito")}
            >
              Creditar
            </button>
            <button
              className={`product-filter-button${tipoAjuste === "debito" ? " product-filter-button-active" : ""}`}
              type="button"
              aria-pressed={tipoAjuste === "debito"}
              onClick={() => setTipoAjuste("debito")}
            >
              Debitar
            </button>
          </div>

          <label className="client-form-field">
            Pontos
            <input type="number" min="1" step="1" value={pontos} onChange={(evento) => setPontos(evento.target.value)} />
          </label>

          <label className="client-form-field client-form-field-wide">
            Justificativa <span aria-hidden="true">*</span>
            <input
              value={justificativa}
              maxLength={300}
              onChange={(evento) => setJustificativa(evento.target.value)}
              placeholder="Ex.: correção de compra registrada sem cliente"
            />
          </label>

          <button className="client-primary-button" type="submit" disabled={salvando}>
            {salvando ? "Registrando..." : "Registrar ajuste"}
          </button>
        </form>
      )}

      {estado.erro && estado.chave === chave ? (
        <ErrorState message={estado.erro} />
      ) : !dados ? (
        <LoadingState message="Carregando extrato..." />
      ) : dados.movimentacoes.totalCount === 0 ? (
        <EmptyState message="Nenhuma movimentação de pontos." />
      ) : (
        <>
          <div className="data-grid-wrapper" aria-busy={estado.chave !== chave}>
            <table className="data-grid">
              <thead>
                <tr>
                  <th scope="col">Data</th>
                  <th scope="col">Tipo</th>
                  <th scope="col">Descrição</th>
                  <th scope="col" className="data-grid-cell-end">
                    Pontos
                  </th>
                </tr>
              </thead>
              <tbody>
                {dados.movimentacoes.items.map((movimentacao) => (
                  <tr key={movimentacao.id}>
                    <td className="data-grid-cell-nowrap">{formatDate(movimentacao.dataCriacao)}</td>
                    <td>{TIPO_MOVIMENTACAO[movimentacao.tipo]}</td>
                    <td>
                      {movimentacao.descricao}
                      {movimentacao.vendaId && (
                        <span className="data-grid-cell-secondary">Venda {codigoCurtoVenda(movimentacao.vendaId)}</span>
                      )}
                      {movimentacao.justificativa && (
                        <span className="data-grid-cell-secondary">Justificativa: {movimentacao.justificativa}</span>
                      )}
                      {movimentacao.nomeFuncionario && (
                        <span className="data-grid-cell-secondary">Por {movimentacao.nomeFuncionario}</span>
                      )}
                    </td>
                    <td
                      className={`data-grid-cell-number ${movimentacao.pontos < 0 ? "loyalty-negative" : "loyalty-positive"}`}
                    >
                      {formatarPontos.format(movimentacao.pontos)}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>

          <Paginacao
            pagina={dados.movimentacoes.page}
            totalPaginas={dados.movimentacoes.totalPages}
            totalRegistros={dados.movimentacoes.totalCount}
            tamanhoPagina={dados.movimentacoes.pageSize}
            desabilitada={estado.chave !== chave}
            onMudarPagina={setPagina}
          />
        </>
      )}
    </section>
  );
}
