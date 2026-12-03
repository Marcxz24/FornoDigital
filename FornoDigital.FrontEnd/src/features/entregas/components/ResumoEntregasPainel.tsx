import { useEffect, useState } from "react";
import { obterResumoEntregas } from "../../../infrastructure/api/entregasApi";
import { EmptyState } from "../../../shared/components/EmptyState";
import { ErrorState } from "../../../shared/components/ErrorState";
import { LoadingState } from "../../../shared/components/LoadingState";
import type { ResumoEntregas, ResumoEntregasGrupo } from "../types/entrega";

interface ResumoEntregasPainelProps {
  /** Período (UTC, ISO) já convertido pela tela. */
  dataInicio: string | null;
  dataFim: string | null;
  /** Muda quando a lista é atualizada, para recarregar o resumo. */
  versao: number;
  onSelecionarBairro: (bairro: string) => void;
}

interface Estado {
  chave: string | null;
  dados: ResumoEntregas | null;
  erro: string | null;
}

const formatarNumero = new Intl.NumberFormat("pt-BR");

function TabelaResumo({
  titulo,
  grupos,
  rotuloGrupo,
  onSelecionar,
}: {
  titulo: string;
  grupos: ResumoEntregasGrupo[];
  rotuloGrupo: string;
  onSelecionar?: (grupo: ResumoEntregasGrupo) => void;
}) {
  return (
    <div className="delivery-summary-card">
      <h3>{titulo}</h3>
      {grupos.length === 0 ? (
        <EmptyState message="Nenhuma entrega no período." />
      ) : (
        <div className="data-grid-wrapper">
          <table className="data-grid">
            <thead>
              <tr>
                <th scope="col">{rotuloGrupo}</th>
                <th scope="col" className="data-grid-cell-end">Total</th>
                <th scope="col" className="data-grid-cell-end">Pendentes</th>
                <th scope="col" className="data-grid-cell-end">Em andamento</th>
                <th scope="col" className="data-grid-cell-end">Concluídas</th>
                <th scope="col" className="data-grid-cell-end">Canceladas</th>
              </tr>
            </thead>
            <tbody>
              {grupos.map((grupo) => (
                <tr key={grupo.chave || "sem"}>
                  <td className="data-grid-cell-primary">
                    {onSelecionar ? (
                      <button className="delivery-link-button" type="button" onClick={() => onSelecionar(grupo)}>
                        {grupo.nome}
                      </button>
                    ) : (
                      grupo.nome
                    )}
                  </td>
                  <td className="data-grid-cell-number">{formatarNumero.format(grupo.total)}</td>
                  <td className="data-grid-cell-number">{formatarNumero.format(grupo.pendentes)}</td>
                  <td className="data-grid-cell-number">{formatarNumero.format(grupo.emAndamento)}</td>
                  <td className="data-grid-cell-number">{formatarNumero.format(grupo.concluidas)}</td>
                  <td className="data-grid-cell-number">{formatarNumero.format(grupo.canceladas)}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
}

/**
 * Quantidade de entregas por bairro (nomes agrupados sem diferenciar acentos e
 * maiúsculas) e por entregador, no período filtrado.
 */
export function ResumoEntregasPainel({ dataInicio, dataFim, versao, onSelecionarBairro }: ResumoEntregasPainelProps) {
  const chave = `${dataInicio ?? ""}|${dataFim ?? ""}|${versao}`;
  const [estado, setEstado] = useState<Estado>({ chave: null, dados: null, erro: null });

  useEffect(() => {
    let ativo = true;

    obterResumoEntregas(dataInicio, dataFim).then(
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
            erro: error instanceof Error ? error.message : "Não foi possível carregar o resumo.",
          });
        }
      },
    );

    return () => {
      ativo = false;
    };
  }, [chave, dataInicio, dataFim]);

  if (estado.erro && estado.chave === chave) {
    return <ErrorState message={estado.erro} />;
  }

  if (!estado.dados) {
    return <LoadingState message="Carregando resumo..." />;
  }

  return (
    <div className="delivery-summary" aria-busy={estado.chave !== chave}>
      <TabelaResumo
        titulo="Por bairro"
        rotuloGrupo="Bairro"
        grupos={estado.dados.porBairro}
        onSelecionar={(grupo) => onSelecionarBairro(grupo.nome)}
      />
      <TabelaResumo titulo="Por entregador" rotuloGrupo="Entregador" grupos={estado.dados.porEntregador} />
    </div>
  );
}
