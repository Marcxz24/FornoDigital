import { useEffect, useState } from "react";
import { useAutenticacao } from "../../autenticacao/hooks/useAutenticacao";
import {
  atribuirEntregador,
  atualizarStatusEntrega,
  listarEntregadores,
  listarEntregas,
} from "../../../infrastructure/api/entregasApi";
import { CabecalhoPagina } from "../../../shared/components/CabecalhoPagina";
import { useListagemPaginada } from "../../../shared/hooks/useListagemPaginada";
import { useValorAtrasado } from "../../../shared/hooks/useValorAtrasado";
import { inicioDoDiaUtc } from "../../../shared/utils/dataHora";
import { confirmarAcao, notificar, solicitarTexto } from "../../../shared/utils/notificacoes";
import { ATRASO_BUSCA_MS, montarQueryString } from "../../../shared/utils/paginacao";
import { ListaEntregas } from "../components/ListaEntregas";
import { ResumoEntregasPainel } from "../components/ResumoEntregasPainel";
import {
  STATUS_ENTREGA,
  codigoCurtoVenda,
  type Entrega,
  type Entregador,
  type FiltrosEntrega,
  type OrdenacaoEntrega,
  type StatusEntrega,
} from "../types/entrega";

type Aba = "lista" | "resumo";

const FILTROS_INICIAIS: FiltrosEntrega = {
  status: null,
  bairro: "",
  entregadorId: "",
  dataInicio: "",
  dataFim: "",
};

const OPCOES_STATUS: { valor: StatusEntrega | null; rotulo: string }[] = [
  { valor: null, rotulo: "Todas" },
  { valor: 1, rotulo: "Pendentes" },
  { valor: 2, rotulo: "Em andamento" },
  { valor: 3, rotulo: "Concluídas" },
  { valor: 4, rotulo: "Canceladas" },
];

/**
 * Converte os filtros da tela na query string enviada à API.
 * O período usa o dia local: de 00:00 da data inicial até 00:00 do dia seguinte à final.
 */
function montarFiltro(filtros: FiltrosEntrega): string {
  return montarQueryString({
    status: filtros.status,
    bairro: filtros.bairro.trim() || null,
    entregadorId: filtros.entregadorId && filtros.entregadorId !== "sem" ? filtros.entregadorId : null,
    semEntregador: filtros.entregadorId === "sem" ? "true" : null,
    dataInicio: inicioDoDiaUtc(filtros.dataInicio),
    dataFim: inicioDoDiaUtc(filtros.dataFim, 1),
  }).replace(/^\?/, "");
}

/**
 * Tela de entregas: acompanhamento paginado com filtros, ações de status,
 * atribuição de entregador e resumo por bairro e por entregador.
 */
export function EntregasPage() {
  const { possuiPermissao } = useAutenticacao();
  const podeAtualizar = possuiPermissao("AtualizarEntregas");

  const [aba, setAba] = useState<Aba>("lista");
  const [filtros, setFiltros] = useState<FiltrosEntrega>(FILTROS_INICIAIS);
  const [entregadores, setEntregadores] = useState<Entregador[]>([]);
  const [processandoId, setProcessandoId] = useState<string | null>(null);
  const [versaoResumo, setVersaoResumo] = useState(0);

  const lista = useListagemPaginada<Entrega, OrdenacaoEntrega, string>({
    carregar: listarEntregas,
    ordenacaoInicial: { campo: "dataCriacao", direcao: "desc" },
    filtroInicial: "",
    mensagemErroPadrao: "Não foi possível carregar as entregas.",
  });

  // O bairro é digitado: aguarda a pausa na digitação antes de filtrar.
  const filtroAplicado = useValorAtrasado(montarFiltro(filtros), ATRASO_BUSCA_MS);
  const { filtro: filtroAtual, alterarFiltro } = lista;

  useEffect(() => {
    if (filtroAplicado !== (filtroAtual ?? "")) {
      alterarFiltro(filtroAplicado);
    }
  }, [filtroAplicado, filtroAtual, alterarFiltro]);

  useEffect(() => {
    let ativo = true;

    listarEntregadores().then(
      (dados) => {
        if (ativo) {
          setEntregadores(dados);
        }
      },
      () => undefined,
    );

    return () => {
      ativo = false;
    };
  }, []);

  function atualizarFiltro<K extends keyof FiltrosEntrega>(campo: K, valor: FiltrosEntrega[K]) {
    setFiltros((atuais) => ({ ...atuais, [campo]: valor }));
  }

  /**
   * Executa uma ação sobre a entrega, notifica e recarrega a lista e o resumo.
   */
  async function executar(entrega: Entrega, acao: () => Promise<Entrega>, sucesso: string) {
    setProcessandoId(entrega.id);

    try {
      await acao();
      void notificar("success", sucesso);
      lista.recarregar();
      setVersaoResumo((atual) => atual + 1);
    } catch (error: unknown) {
      void notificar("error", error instanceof Error ? error.message : "Não foi possível atualizar a entrega.");
    } finally {
      setProcessandoId(null);
    }
  }

  function atribuir(entrega: Entrega, entregadorId: string) {
    const nome = entregadores.find((item) => item.id === entregadorId)?.nome ?? "entregador";

    void executar(
      entrega,
      () => atribuirEntregador(entrega.id, entregadorId),
      `Entrega da venda ${codigoCurtoVenda(entrega.vendaId)} atribuída a ${nome}.`,
    );
  }

  async function alterarStatus(entrega: Entrega, status: StatusEntrega) {
    const codigo = codigoCurtoVenda(entrega.vendaId);

    if (status === 4) {
      const motivo = await solicitarTexto(
        "Cancelar entrega?",
        `A entrega da venda ${codigo} será cancelada. A venda continua registrada.`,
        { rotulo: "Motivo do cancelamento", tamanhoMaximo: 300, mensagemObrigatoria: "Informe o motivo." },
      );

      if (motivo === null) {
        return;
      }

      await executar(entrega, () => atualizarStatusEntrega(entrega.id, 4, motivo), `Entrega da venda ${codigo} cancelada.`);
      return;
    }

    const confirmou = await confirmarAcao(
      status === 2 ? "Iniciar entrega?" : "Concluir entrega?",
      status === 2
        ? `Confirma a saída da entrega da venda ${codigo} com ${entrega.nomeEntregador ?? "o entregador"}?`
        : `Confirma que o pedido da venda ${codigo} foi entregue?`,
    );

    if (!confirmou) {
      return;
    }

    await executar(
      entrega,
      () => atualizarStatusEntrega(entrega.id, status, null),
      `Entrega da venda ${codigo}: ${STATUS_ENTREGA[status].toLocaleLowerCase("pt-BR")}.`,
    );
  }

  const filtrosAplicados = Boolean(lista.buscaAplicada || filtroAplicado);
  const formatarNumero = new Intl.NumberFormat("pt-BR");

  return (
    <main className="page-content clients-page delivery-page">
      <CabecalhoPagina
        secao="Logística"
        titulo="Entregas"
        descricao="Acompanhe as entregas das vendas, defina o entregador e atualize o status."
      />

      <section className="client-list-section" aria-label="Entregas">
        <div className="product-filter-group delivery-tabs" role="tablist" aria-label="Visualização">
          <button
            className={`product-filter-button${aba === "lista" ? " product-filter-button-active" : ""}`}
            type="button"
            role="tab"
            aria-selected={aba === "lista"}
            onClick={() => setAba("lista")}
          >
            Entregas
          </button>
          <button
            className={`product-filter-button${aba === "resumo" ? " product-filter-button-active" : ""}`}
            type="button"
            role="tab"
            aria-selected={aba === "resumo"}
            onClick={() => setAba("resumo")}
          >
            Por bairro e entregador
          </button>
        </div>

        <div className="delivery-filters">
          {aba === "lista" && (
            <label className="client-search-field">
              <span className="client-search-icon" aria-hidden="true">
                <svg viewBox="0 0 24 24">
                  <circle cx="10.8" cy="10.8" r="6.8" />
                  <path d="m16 16 4.5 4.5" />
                </svg>
              </span>
              <span className="sr-only">Buscar entregas</span>
              <input
                type="search"
                value={lista.termoBusca}
                maxLength={100}
                onChange={(evento) => lista.alterarBusca(evento.target.value)}
                placeholder="Buscar por cliente, rua, bairro ou telefone"
              />
            </label>
          )}

          {aba === "lista" && (
            <>
              <label className="client-form-field">
                Bairro
                <input
                  value={filtros.bairro}
                  maxLength={100}
                  onChange={(evento) => atualizarFiltro("bairro", evento.target.value)}
                  placeholder="Todos"
                />
              </label>

              <label className="client-form-field">
                Entregador
                <select
                  value={filtros.entregadorId}
                  onChange={(evento) => atualizarFiltro("entregadorId", evento.target.value)}
                >
                  <option value="">Todos</option>
                  <option value="sem">Sem entregador</option>
                  {entregadores.map((entregador) => (
                    <option key={entregador.id} value={entregador.id}>
                      {entregador.nome}
                    </option>
                  ))}
                </select>
              </label>
            </>
          )}

          <label className="client-form-field">
            De
            <input
              type="date"
              value={filtros.dataInicio}
              onChange={(evento) => atualizarFiltro("dataInicio", evento.target.value)}
            />
          </label>

          <label className="client-form-field">
            Até
            <input
              type="date"
              value={filtros.dataFim}
              onChange={(evento) => atualizarFiltro("dataFim", evento.target.value)}
            />
          </label>
        </div>

        {aba === "lista" ? (
          <>
            <div className="delivery-status-row">
              <div className="product-filter-group" aria-label="Filtrar por status">
                {OPCOES_STATUS.map((opcao) => (
                  <button
                    className={`product-filter-button${filtros.status === opcao.valor ? " product-filter-button-active" : ""}`}
                    type="button"
                    key={opcao.rotulo}
                    aria-pressed={filtros.status === opcao.valor}
                    onClick={() => atualizarFiltro("status", opcao.valor)}
                  >
                    {opcao.rotulo}
                  </button>
                ))}
              </div>

              <span className="client-count-badge" aria-live="polite">
                {lista.possuiDados
                  ? `${formatarNumero.format(lista.totalRegistros)} ${lista.totalRegistros === 1 ? "entrega" : "entregas"}`
                  : "Carregando..."}
              </span>
            </div>

            <ListaEntregas
              entregas={lista.itens}
              entregadores={entregadores}
              totalRegistros={lista.totalRegistros}
              pagina={lista.pagina}
              totalPaginas={lista.totalPaginas}
              tamanhoPagina={lista.tamanhoPagina}
              possuiDados={lista.possuiDados}
              carregando={lista.carregando}
              erro={lista.erro}
              ordenacao={lista.ordenacao}
              filtrosAplicados={filtrosAplicados}
              processandoId={processandoId}
              onOrdenar={lista.ordenarPor}
              onMudarPagina={lista.irParaPagina}
              onRecarregar={lista.recarregar}
              onAtribuir={podeAtualizar ? atribuir : undefined}
              onAlterarStatus={podeAtualizar ? (entrega, status) => void alterarStatus(entrega, status) : undefined}
            />
          </>
        ) : (
          <ResumoEntregasPainel
            dataInicio={inicioDoDiaUtc(filtros.dataInicio)}
            dataFim={inicioDoDiaUtc(filtros.dataFim, 1)}
            versao={versaoResumo}
            onSelecionarBairro={(bairro) => {
              atualizarFiltro("bairro", bairro);
              setAba("lista");
            }}
          />
        )}
      </section>
    </main>
  );
}
