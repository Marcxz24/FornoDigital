import { useEffect, useState } from "react";
import { useAutenticacao } from "../../autenticacao/hooks/useAutenticacao";
import type { Produto } from "../../produtos/types/produto";
import { listarProdutos } from "../../../infrastructure/api/produtosApi";
import { cadastrarOferta, cancelarOferta, editarOferta, listarOfertas } from "../../../infrastructure/api/ofertasApi";
import { CabecalhoOrdenavel } from "../../../shared/components/CabecalhoOrdenavel";
import { CabecalhoPagina } from "../../../shared/components/CabecalhoPagina";
import { EmptyState } from "../../../shared/components/EmptyState";
import { ErrorState } from "../../../shared/components/ErrorState";
import { LoadingState } from "../../../shared/components/LoadingState";
import { Paginacao } from "../../../shared/components/Paginacao";
import { useListagemPaginada } from "../../../shared/hooks/useListagemPaginada";
import { formatCurrency } from "../../../shared/utils/formatCurrency";
import { formatDate } from "../../../shared/utils/formatDate";
import { confirmarAcao, notificar } from "../../../shared/utils/notificacoes";
import { OfertaForm } from "../components/OfertaForm";
import {
  SITUACAO_OFERTA,
  type FiltroOferta,
  type Oferta,
  type OfertaRequest,
  type OrdenacaoOferta,
  type SituacaoOferta,
} from "../types/oferta";

const FILTROS: { valor: FiltroOferta; rotulo: string }[] = [
  { valor: "todas", rotulo: "Todas" },
  { valor: "2", rotulo: "Ativas" },
  { valor: "1", rotulo: "Agendadas" },
  { valor: "5", rotulo: "Esgotadas" },
  { valor: "3", rotulo: "Encerradas" },
  { valor: "4", rotulo: "Canceladas" },
];

const VARIANTE: Record<SituacaoOferta, string> = {
  1: "neutro",
  2: "ativo",
  3: "inativo",
  4: "inativo",
  5: "alerta",
};

const formatarQuantidade = new Intl.NumberFormat("pt-BR", { maximumFractionDigits: 3 });

/**
 * Ofertas do dia: listagem, cadastro, edição e cancelamento.
 * As ofertas ativas são aplicadas automaticamente nas vendas pelo backend.
 */
export function OfertasPage() {
  const { possuiPermissao } = useAutenticacao();
  const podeGerenciar = possuiPermissao("GerenciarOfertas");
  const [modo, setModo] = useState<"fechado" | "novo" | "editar">("fechado");
  const [selecionada, setSelecionada] = useState<Oferta | null>(null);
  const [produtos, setProdutos] = useState<Produto[]>([]);
  const [salvando, setSalvando] = useState(false);

  const lista = useListagemPaginada<Oferta, OrdenacaoOferta, FiltroOferta>({
    carregar: listarOfertas,
    ordenacaoInicial: { campo: "inicio", direcao: "desc" },
    filtroInicial: "todas",
    mensagemErroPadrao: "Não foi possível carregar as ofertas.",
    habilitado: modo === "fechado",
  });

  useEffect(() => {
    if (!podeGerenciar) {
      return;
    }

    let ativo = true;

    listarProdutos().then(
      (dados) => {
        if (ativo) {
          setProdutos(dados.filter((produto) => produto.disponivel));
        }
      },
      () => undefined,
    );

    return () => {
      ativo = false;
    };
  }, [podeGerenciar]);

  function abrir(oferta: Oferta | null) {
    setSelecionada(oferta);
    setModo(oferta ? "editar" : "novo");
  }

  function fechar() {
    setModo("fechado");
    setSelecionada(null);
  }

  async function salvar(request: OfertaRequest) {
    setSalvando(true);

    try {
      const oferta = selecionada ? await editarOferta(selecionada.id, request) : await cadastrarOferta(request);
      void notificar("success", `Oferta "${oferta.titulo}" ${selecionada ? "atualizada" : "cadastrada"}.`);
      fechar();
    } catch (error: unknown) {
      void notificar("error", error instanceof Error ? error.message : "Não foi possível salvar a oferta.");
      throw error;
    } finally {
      setSalvando(false);
    }
  }

  async function cancelar(oferta: Oferta) {
    const confirmou = await confirmarAcao(
      "Cancelar oferta?",
      `"${oferta.titulo}" deixará de ser aplicada nas próximas vendas. As vendas já registradas mantêm o preço praticado.`,
    );

    if (!confirmou) {
      return;
    }

    try {
      await cancelarOferta(oferta.id);
      void notificar("success", `Oferta "${oferta.titulo}" cancelada.`);
      lista.recarregar();
    } catch (error: unknown) {
      void notificar("error", error instanceof Error ? error.message : "Não foi possível cancelar a oferta.");
    }
  }

  return (
    <main className="page-content clients-page promotions-page">
      <CabecalhoPagina
        secao="Promoções"
        titulo="Ofertas do dia"
        descricao="Preços promocionais aplicados automaticamente no caixa durante o período da oferta."
        acoes={
          podeGerenciar &&
          modo === "fechado" && (
            <button className="client-primary-button" type="button" onClick={() => abrir(null)}>
              <span aria-hidden="true">+</span>
              Cadastrar oferta
            </button>
          )
        }
      />

      {modo !== "fechado" ? (
        <section className="client-form-panel">
          <header className="client-section-heading">
            <div>
              <p className="client-eyebrow">{modo === "novo" ? "Nova oferta" : "Atualização"}</p>
              <h2>{modo === "novo" ? "Cadastrar oferta" : `Editar "${selecionada?.titulo ?? ""}"`}</h2>
            </div>
          </header>

          <OfertaForm
            oferta={selecionada}
            produtos={produtos}
            salvando={salvando}
            onSalvar={salvar}
            onCancelar={fechar}
          />
        </section>
      ) : (
        <section className="client-list-section" aria-label="Ofertas">
          <div className="product-toolbar employee-toolbar">
            <label className="client-search-field">
              <span className="client-search-icon" aria-hidden="true">
                <svg viewBox="0 0 24 24">
                  <circle cx="10.8" cy="10.8" r="6.8" />
                  <path d="m16 16 4.5 4.5" />
                </svg>
              </span>
              <span className="sr-only">Buscar ofertas</span>
              <input
                type="search"
                value={lista.termoBusca}
                maxLength={100}
                onChange={(evento) => lista.alterarBusca(evento.target.value)}
                placeholder="Buscar por título ou produto"
              />
            </label>

            <div className="product-filter-group" aria-label="Filtrar por situação">
              {FILTROS.map((opcao) => (
                <button
                  className={`product-filter-button${lista.filtro === opcao.valor ? " product-filter-button-active" : ""}`}
                  type="button"
                  key={opcao.valor}
                  aria-pressed={lista.filtro === opcao.valor}
                  onClick={() => lista.alterarFiltro(opcao.valor)}
                >
                  {opcao.rotulo}
                </button>
              ))}
            </div>
          </div>

          {lista.erro ? (
            <ErrorState message={lista.erro} />
          ) : !lista.possuiDados ? (
            <LoadingState message="Carregando ofertas..." />
          ) : lista.totalRegistros === 0 && !lista.carregando ? (
            <EmptyState message="Nenhuma oferta encontrada." />
          ) : (
            <>
              <div className="data-grid-wrapper" aria-busy={lista.carregando}>
                <table className="data-grid">
                  <thead>
                    <tr>
                      <CabecalhoOrdenavel campo="titulo" rotulo="Oferta" ordenacao={lista.ordenacao} onOrdenar={lista.ordenarPor} />
                      <th scope="col" className="data-grid-cell-end">Preço</th>
                      <CabecalhoOrdenavel campo="inicio" rotulo="Início" ordenacao={lista.ordenacao} onOrdenar={lista.ordenarPor} />
                      <CabecalhoOrdenavel campo="fim" rotulo="Encerramento" ordenacao={lista.ordenacao} onOrdenar={lista.ordenarPor} />
                      <th scope="col">Vendidas</th>
                      <th scope="col">Situação</th>
                      {podeGerenciar && (
                        <th scope="col" className="data-grid-actions-column">
                          Ações
                        </th>
                      )}
                    </tr>
                  </thead>
                  <tbody>
                    {lista.itens.map((oferta) => {
                      const editavel = oferta.situacao === 1 || oferta.situacao === 2 || oferta.situacao === 5;

                      return (
                        <tr key={oferta.id}>
                          <td className="data-grid-cell-primary">
                            {oferta.titulo}
                            <span className="data-grid-cell-secondary">{oferta.nomeProduto}</span>
                          </td>
                          <td className="data-grid-cell-number">
                            <s className="sale-original-price">{formatCurrency(oferta.precoProduto)}</s>{" "}
                            {formatCurrency(oferta.precoPromocional)}
                          </td>
                          <td className="data-grid-cell-nowrap">{formatDate(oferta.inicioUtc)}</td>
                          <td className="data-grid-cell-nowrap">{formatDate(oferta.fimUtc)}</td>
                          <td className="data-grid-cell-nowrap">
                            {formatarQuantidade.format(oferta.quantidadeVendida)}
                            {oferta.quantidadeLimite !== null && ` de ${formatarQuantidade.format(oferta.quantidadeLimite)}`}
                            {oferta.limitePorCliente !== null && (
                              <span className="data-grid-cell-secondary">
                                Até {formatarQuantidade.format(oferta.limitePorCliente)} por cliente
                              </span>
                            )}
                          </td>
                          <td>
                            <span className={`employee-status employee-status-${VARIANTE[oferta.situacao]}`}>
                              {SITUACAO_OFERTA[oferta.situacao]}
                            </span>
                          </td>
                          {podeGerenciar && (
                            <td className="data-grid-actions-column">
                              {editavel && (
                                <div className="data-grid-actions">
                                  <button
                                    className="client-icon-button"
                                    type="button"
                                    onClick={() => abrir(oferta)}
                                    aria-label={`Editar ${oferta.titulo}`}
                                    title="Editar"
                                  >
                                    <svg viewBox="0 0 24 24" aria-hidden="true">
                                      <path d="m14 5 5 5M4 20l4.5-1 10-10a2.1 2.1 0 0 0-3-3l-10 10L4 20Z" />
                                    </svg>
                                  </button>
                                  <button
                                    className="client-icon-button client-icon-button-danger"
                                    type="button"
                                    onClick={() => void cancelar(oferta)}
                                    aria-label={`Cancelar ${oferta.titulo}`}
                                    title="Cancelar oferta"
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
