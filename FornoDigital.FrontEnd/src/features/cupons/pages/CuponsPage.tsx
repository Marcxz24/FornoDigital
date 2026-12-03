import { useState } from "react";
import { alterarStatusCupom, cadastrarCupom, editarCupom, listarCupons } from "../../../infrastructure/api/cuponsApi";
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
import { CupomForm } from "../components/CupomForm";
import { UtilizacoesCupomPainel } from "../components/UtilizacoesCupomPainel";
import {
  SITUACAO_CUPOM,
  type Cupom,
  type CupomRequest,
  type FiltroCupom,
  type OrdenacaoCupom,
  type SituacaoCupom,
} from "../types/cupom";

type Modo = "fechado" | "novo" | "editar" | "historico";

const FILTROS: { valor: FiltroCupom; rotulo: string }[] = [
  { valor: "todos", rotulo: "Todos" },
  { valor: "1", rotulo: "Ativos" },
  { valor: "2", rotulo: "Agendados" },
  { valor: "4", rotulo: "Esgotados" },
  { valor: "3", rotulo: "Expirados" },
  { valor: "5", rotulo: "Inativos" },
];

const VARIANTE: Record<SituacaoCupom, string> = {
  1: "ativo",
  2: "neutro",
  3: "inativo",
  4: "alerta",
  5: "inativo",
};

/**
 * Descreve o desconto do cupom (ex.: "10% (máx. R$ 20,00)" ou "R$ 5,00").
 */
function descreverDesconto(cupom: Cupom): string {
  if (cupom.tipo === 1) {
    return formatCurrency(cupom.valor);
  }

  const percentual = `${cupom.valor.toLocaleString("pt-BR")}%`;

  return cupom.descontoMaximo !== null ? `${percentual} (máx. ${formatCurrency(cupom.descontoMaximo)})` : percentual;
}

/**
 * Cupons de desconto: cadastro, edição, ativação e histórico de uso.
 * O Caixa apenas digita o código na venda; a validação é feita pela API.
 */
export function CuponsPage() {
  const [modo, setModo] = useState<Modo>("fechado");
  const [selecionado, setSelecionado] = useState<Cupom | null>(null);
  const [salvando, setSalvando] = useState(false);

  const lista = useListagemPaginada<Cupom, OrdenacaoCupom, FiltroCupom>({
    carregar: listarCupons,
    ordenacaoInicial: { campo: "dataCadastro", direcao: "desc" },
    filtroInicial: "todos",
    mensagemErroPadrao: "Não foi possível carregar os cupons.",
    habilitado: modo === "fechado",
  });

  function abrir(novoModo: Modo, cupom: Cupom | null) {
    setSelecionado(cupom);
    setModo(novoModo);
  }

  function fechar() {
    setModo("fechado");
    setSelecionado(null);
  }

  async function salvar(request: CupomRequest) {
    setSalvando(true);

    try {
      const cupom = selecionado ? await editarCupom(selecionado.id, request) : await cadastrarCupom(request);
      void notificar("success", `Cupom ${cupom.codigo} ${selecionado ? "atualizado" : "cadastrado"}.`);
      fechar();
    } catch (error: unknown) {
      void notificar("error", error instanceof Error ? error.message : "Não foi possível salvar o cupom.");
      throw error;
    } finally {
      setSalvando(false);
    }
  }

  async function alternarStatus(cupom: Cupom) {
    const confirmou = await confirmarAcao(
      cupom.ativo ? "Desativar cupom?" : "Ativar cupom?",
      cupom.ativo
        ? `O cupom ${cupom.codigo} deixará de ser aceito nas vendas. O histórico é mantido.`
        : `O cupom ${cupom.codigo} voltará a ser aceito dentro da validade.`,
    );

    if (!confirmou) {
      return;
    }

    try {
      await alterarStatusCupom(cupom.id, !cupom.ativo);
      void notificar("success", `Cupom ${cupom.codigo} ${cupom.ativo ? "desativado" : "ativado"}.`);
      lista.recarregar();
    } catch (error: unknown) {
      void notificar("error", error instanceof Error ? error.message : "Não foi possível alterar o cupom.");
    }
  }

  return (
    <main className="page-content clients-page promotions-page">
      <CabecalhoPagina
        secao="Promoções"
        titulo="Cupons de desconto"
        descricao="Cadastre cupons com validade e limites de uso. O código é validado no registro da venda."
        acoes={
          modo === "fechado" && (
            <button className="client-primary-button" type="button" onClick={() => abrir("novo", null)}>
              <span aria-hidden="true">+</span>
              Cadastrar cupom
            </button>
          )
        }
      />

      {modo === "historico" && selecionado ? (
        <UtilizacoesCupomPainel cupom={selecionado} onFechar={fechar} />
      ) : modo !== "fechado" ? (
        <section className="client-form-panel">
          <header className="client-section-heading">
            <div>
              <p className="client-eyebrow">{modo === "novo" ? "Novo cupom" : "Atualização"}</p>
              <h2>{modo === "novo" ? "Cadastrar cupom" : `Editar cupom ${selecionado?.codigo ?? ""}`}</h2>
            </div>
          </header>
          <CupomForm cupom={selecionado} salvando={salvando} onSalvar={salvar} onCancelar={fechar} />
        </section>
      ) : (
        <section className="client-list-section" aria-label="Cupons">
          <div className="product-toolbar employee-toolbar">
            <label className="client-search-field">
              <span className="client-search-icon" aria-hidden="true">
                <svg viewBox="0 0 24 24">
                  <circle cx="10.8" cy="10.8" r="6.8" />
                  <path d="m16 16 4.5 4.5" />
                </svg>
              </span>
              <span className="sr-only">Buscar cupons</span>
              <input
                type="search"
                value={lista.termoBusca}
                maxLength={100}
                onChange={(evento) => lista.alterarBusca(evento.target.value)}
                placeholder="Buscar por código ou descrição"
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
            <LoadingState message="Carregando cupons..." />
          ) : lista.totalRegistros === 0 && !lista.carregando ? (
            <EmptyState message="Nenhum cupom encontrado." />
          ) : (
            <>
              <div className="data-grid-wrapper" aria-busy={lista.carregando}>
                <table className="data-grid">
                  <thead>
                    <tr>
                      <CabecalhoOrdenavel campo="codigo" rotulo="Cupom" ordenacao={lista.ordenacao} onOrdenar={lista.ordenarPor} />
                      <th scope="col">Desconto</th>
                      <CabecalhoOrdenavel campo="validade" rotulo="Validade" ordenacao={lista.ordenacao} onOrdenar={lista.ordenarPor} />
                      <CabecalhoOrdenavel
                        campo="utilizacoes"
                        rotulo="Usos"
                        ordenacao={lista.ordenacao}
                        onOrdenar={lista.ordenarPor}
                      />
                      <th scope="col">Situação</th>
                      <th scope="col" className="data-grid-actions-column">
                        Ações
                      </th>
                    </tr>
                  </thead>
                  <tbody>
                    {lista.itens.map((cupom) => (
                      <tr key={cupom.id}>
                        <td className="data-grid-cell-primary">
                          {cupom.codigo}
                          <span className="data-grid-cell-secondary">{cupom.descricao}</span>
                        </td>
                        <td>
                          {descreverDesconto(cupom)}
                          {cupom.valorMinimoCompra !== null && (
                            <span className="data-grid-cell-secondary">
                              Compra mínima {formatCurrency(cupom.valorMinimoCompra)}
                            </span>
                          )}
                        </td>
                        <td className="data-grid-cell-nowrap">
                          {formatDate(cupom.inicioUtc)}
                          <span className="data-grid-cell-secondary">até {formatDate(cupom.fimUtc)}</span>
                        </td>
                        <td className="data-grid-cell-nowrap">
                          {cupom.quantidadeUtilizada}
                          {cupom.limiteUtilizacoes !== null && ` de ${cupom.limiteUtilizacoes}`}
                          <span className="data-grid-cell-secondary">{formatCurrency(cupom.totalDescontado)} concedidos</span>
                          {cupom.limitePorCliente !== null && (
                            <span className="data-grid-cell-secondary">Até {cupom.limitePorCliente} por cliente</span>
                          )}
                        </td>
                        <td>
                          <span className={`employee-status employee-status-${VARIANTE[cupom.situacao]}`}>
                            {SITUACAO_CUPOM[cupom.situacao]}
                          </span>
                        </td>
                        <td className="data-grid-actions-column">
                          <div className="data-grid-actions">
                            <button
                              className="client-icon-button"
                              type="button"
                              onClick={() => abrir("historico", cupom)}
                              aria-label={`Histórico de uso de ${cupom.codigo}`}
                              title="Histórico de utilização"
                            >
                              <svg viewBox="0 0 24 24" aria-hidden="true">
                                <path d="M4 5h16M4 12h16M4 19h10" />
                              </svg>
                            </button>
                            <button
                              className="client-icon-button"
                              type="button"
                              onClick={() => abrir("editar", cupom)}
                              aria-label={`Editar ${cupom.codigo}`}
                              title="Editar"
                            >
                              <svg viewBox="0 0 24 24" aria-hidden="true">
                                <path d="m14 5 5 5M4 20l4.5-1 10-10a2.1 2.1 0 0 0-3-3l-10 10L4 20Z" />
                              </svg>
                            </button>
                            <button
                              className={`client-icon-button${cupom.ativo ? " client-icon-button-danger" : ""}`}
                              type="button"
                              onClick={() => void alternarStatus(cupom)}
                              aria-label={`${cupom.ativo ? "Desativar" : "Ativar"} ${cupom.codigo}`}
                              title={cupom.ativo ? "Desativar" : "Ativar"}
                            >
                              <svg viewBox="0 0 24 24" aria-hidden="true">
                                <path d="M12 3v9M6.3 6.3a8 8 0 1 0 11.4 0" />
                              </svg>
                            </button>
                          </div>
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
