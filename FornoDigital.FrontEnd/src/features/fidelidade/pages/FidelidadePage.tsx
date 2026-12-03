import { useEffect, useState } from "react";
import { useAutenticacao } from "../../autenticacao/hooks/useAutenticacao";
import { listarClientesFidelidade, obterRegrasFidelidade } from "../../../infrastructure/api/fidelidadeApi";
import { CabecalhoOrdenavel } from "../../../shared/components/CabecalhoOrdenavel";
import { CabecalhoPagina } from "../../../shared/components/CabecalhoPagina";
import { EmptyState } from "../../../shared/components/EmptyState";
import { ErrorState } from "../../../shared/components/ErrorState";
import { LoadingState } from "../../../shared/components/LoadingState";
import { Paginacao } from "../../../shared/components/Paginacao";
import { useListagemPaginada } from "../../../shared/hooks/useListagemPaginada";
import { formatCurrency } from "../../../shared/utils/formatCurrency";
import { ExtratoFidelidadePainel } from "../components/ExtratoFidelidadePainel";
import type {
  ClienteFidelidade,
  FiltroClienteFidelidade,
  OrdenacaoClienteFidelidade,
  RegrasFidelidade,
} from "../types/fidelidade";

const formatarNumero = new Intl.NumberFormat("pt-BR");

/**
 * Programa de fidelidade: saldo dos clientes, extrato e ajustes manuais.
 * Pontos de compras e resgates são lançados automaticamente nas vendas.
 */
export function FidelidadePage() {
  const { possuiPermissao } = useAutenticacao();
  const podeAjustar = possuiPermissao("AjustarPontos");
  const [clienteSelecionado, setClienteSelecionado] = useState<string | null>(null);
  const [regras, setRegras] = useState<RegrasFidelidade | null>(null);

  const lista = useListagemPaginada<ClienteFidelidade, OrdenacaoClienteFidelidade, FiltroClienteFidelidade>({
    carregar: listarClientesFidelidade,
    ordenacaoInicial: { campo: "saldo", direcao: "desc" },
    filtroInicial: "todos",
    mensagemErroPadrao: "Não foi possível carregar os clientes.",
    habilitado: clienteSelecionado === null,
  });

  useEffect(() => {
    let ativo = true;

    obterRegrasFidelidade().then(
      (dados) => {
        if (ativo) {
          setRegras(dados);
        }
      },
      () => undefined,
    );

    return () => {
      ativo = false;
    };
  }, []);

  return (
    <main className="page-content clients-page loyalty-page">
      <CabecalhoPagina
        secao="Relacionamento"
        titulo="Fidelidade"
        descricao="Consulte o saldo e o extrato de pontos dos clientes."
      />

      {regras && (
        <p className="loyalty-rules" role="note">
          Regra em vigor: {formatarNumero.format(regras.pontosPorReal)} ponto por R$ 1,00 pago (arredondado para baixo).
          Resgate a partir de {formatarNumero.format(regras.pontosMinimosResgate)} pontos; cada ponto vale{" "}
          {formatCurrency(regras.valorPorPonto)}, até {formatarNumero.format(regras.percentualMaximoResgate * 100)}% do
          valor da compra.
        </p>
      )}

      {clienteSelecionado ? (
        <ExtratoFidelidadePainel
          key={clienteSelecionado}
          clienteId={clienteSelecionado}
          podeAjustar={podeAjustar}
          onFechar={() => setClienteSelecionado(null)}
          onAjustado={lista.recarregar}
        />
      ) : (
        <section className="client-list-section" aria-labelledby="loyalty-list-title">
          <header className="client-section-heading">
            <div>
              <p className="client-eyebrow">Clientes</p>
              <h2 id="loyalty-list-title">Saldo de pontos</h2>
            </div>
            <span className="client-count-badge" aria-live="polite">
              {lista.possuiDados
                ? `${formatarNumero.format(lista.totalRegistros)} ${lista.totalRegistros === 1 ? "cliente" : "clientes"}`
                : "Carregando..."}
            </span>
          </header>

          <div className="product-toolbar employee-toolbar">
            <label className="client-search-field">
              <span className="client-search-icon" aria-hidden="true">
                <svg viewBox="0 0 24 24">
                  <circle cx="10.8" cy="10.8" r="6.8" />
                  <path d="m16 16 4.5 4.5" />
                </svg>
              </span>
              <span className="sr-only">Buscar clientes</span>
              <input
                type="search"
                value={lista.termoBusca}
                maxLength={100}
                onChange={(evento) => lista.alterarBusca(evento.target.value)}
                placeholder="Buscar por nome, CPF ou telefone"
              />
            </label>

            <div className="product-filter-group" aria-label="Filtrar clientes">
              {(["todos", "comSaldo"] as const).map((valor) => (
                <button
                  className={`product-filter-button${lista.filtro === valor ? " product-filter-button-active" : ""}`}
                  type="button"
                  key={valor}
                  aria-pressed={lista.filtro === valor}
                  onClick={() => lista.alterarFiltro(valor)}
                >
                  {valor === "todos" ? "Todos" : "Com pontos"}
                </button>
              ))}
            </div>
          </div>

          {lista.erro ? (
            <ErrorState message={lista.erro} />
          ) : !lista.possuiDados ? (
            <LoadingState message="Carregando clientes..." />
          ) : lista.totalRegistros === 0 && !lista.carregando ? (
            <EmptyState message="Nenhum cliente encontrado." />
          ) : (
            <>
              <div className="data-grid-wrapper" aria-busy={lista.carregando}>
                <table className="data-grid">
                  <thead>
                    <tr>
                      <CabecalhoOrdenavel campo="nome" rotulo="Cliente" ordenacao={lista.ordenacao} onOrdenar={lista.ordenarPor} />
                      <th scope="col">Telefone</th>
                      <CabecalhoOrdenavel
                        campo="saldo"
                        rotulo="Saldo de pontos"
                        ordenacao={lista.ordenacao}
                        onOrdenar={lista.ordenarPor}
                        alinhamento="fim"
                      />
                      <th scope="col" className="data-grid-actions-column">
                        Ações
                      </th>
                    </tr>
                  </thead>
                  <tbody>
                    {lista.itens.map((cliente) => (
                      <tr key={cliente.clienteId}>
                        <td className="data-grid-cell-primary">{cliente.nome}</td>
                        <td>{cliente.telefone ?? <span className="data-grid-cell-muted">Não informado</span>}</td>
                        <td className="data-grid-cell-number">{formatarNumero.format(cliente.saldoPontos)}</td>
                        <td className="data-grid-actions-column">
                          <button
                            className="client-secondary-button"
                            type="button"
                            onClick={() => setClienteSelecionado(cliente.clienteId)}
                          >
                            Ver extrato
                          </button>
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>

              <Paginacao
                pagina={lista.pagina}
                totalPaginas={lista.totalPaginas}
                totalRegistros={lista.totalRegistros}
                tamanhoPagina={lista.tamanhoPagina}
                desabilitada={lista.carregando}
                onMudarPagina={lista.irParaPagina}
              />
            </>
          )}
        </section>
      )}
    </main>
  );
}
