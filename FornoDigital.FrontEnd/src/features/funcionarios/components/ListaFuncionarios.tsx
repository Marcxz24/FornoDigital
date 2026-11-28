import type {
  FiltroFuncionario,
  Funcionario,
  OrdenacaoFuncionario,
} from "../types/funcionario";
import type { Ordenacao } from "../../../shared/types/paginacao";
import { CabecalhoOrdenavel } from "../../../shared/components/CabecalhoOrdenavel";
import { EmptyState } from "../../../shared/components/EmptyState";
import { ErrorState } from "../../../shared/components/ErrorState";
import { LoadingState } from "../../../shared/components/LoadingState";
import { Paginacao } from "../../../shared/components/Paginacao";

interface ListaFuncionariosProps {
  funcionarios: Funcionario[];
  totalRegistros: number;
  pagina: number;
  totalPaginas: number;
  tamanhoPagina: number;
  possuiDados: boolean;
  carregando: boolean;
  erro: string | null;
  termoBusca: string;
  buscaAplicada: string;
  filtro: FiltroFuncionario;
  ordenacao: Ordenacao<OrdenacaoFuncionario>;
  alterandoStatusId: string | null;
  /** Identificador do funcionário autenticado, que não pode desativar a si mesmo. */
  funcionarioAtualId: string;
  onBuscaChange: (termo: string) => void;
  onFiltroChange: (filtro: FiltroFuncionario) => void;
  onOrdenar: (campo: OrdenacaoFuncionario) => void;
  onMudarPagina: (pagina: number) => void;
  onRecarregar: () => void;
  /** Ações de gestão; quando ausentes (por exemplo, para Gerente), a lista fica somente leitura. */
  onEditar?: (funcionario: Funcionario) => void;
  onGerenciarAcesso?: (funcionario: Funcionario) => void;
  onAlternarStatus?: (funcionario: Funcionario) => void;
}

const formatarNumero = new Intl.NumberFormat("pt-BR");

const filtros: { valor: FiltroFuncionario; rotulo: string }[] = [
  { valor: "ativos", rotulo: "Ativos" },
  { valor: "inativos", rotulo: "Inativos" },
  { valor: "todos", rotulo: "Todos" },
];

/**
 * Descreve a situação do funcionário e da conta de acesso em uma etiqueta.
 */
function descreverSituacao(funcionario: Funcionario): {
  texto: string;
  variante: "ativo" | "inativo" | "alerta" | "neutro";
} {
  if (!funcionario.ativo) {
    return { texto: "Inativo", variante: "inativo" };
  }

  if (!funcionario.conta) {
    return { texto: "Sem acesso", variante: "neutro" };
  }

  if (funcionario.conta.bloqueada) {
    return { texto: "Bloqueado", variante: "alerta" };
  }

  if (funcionario.conta.deveTrocarSenha) {
    return { texto: "Troca de senha pendente", variante: "alerta" };
  }

  return { texto: "Ativo", variante: "ativo" };
}

/**
 * Apresenta a página de funcionários recebida da API em formato de grid,
 * com busca, filtro de situação, ordenação, paginação e as ações permitidas.
 * Este componente não chama a API: os parâmetros são repassados à página.
 */
export function ListaFuncionarios({
  funcionarios,
  totalRegistros,
  pagina,
  totalPaginas,
  tamanhoPagina,
  possuiDados,
  carregando,
  erro,
  termoBusca,
  buscaAplicada,
  filtro,
  ordenacao,
  alterandoStatusId,
  funcionarioAtualId,
  onBuscaChange,
  onFiltroChange,
  onOrdenar,
  onMudarPagina,
  onRecarregar,
  onEditar,
  onGerenciarAcesso,
  onAlternarStatus,
}: ListaFuncionariosProps) {
  const possuiAcoes = Boolean(onEditar || onGerenciarAcesso || onAlternarStatus);

  /**
   * Escolhe o conteúdo principal conforme o estado da consulta.
   * Durante novas consultas, a grid anterior continua visível e esmaecida.
   */
  function renderizarConteudo() {
    if (erro) {
      return (
        <div>
          <ErrorState message={erro} />
          <button className="client-secondary-button" type="button" onClick={onRecarregar}>
            Tentar novamente
          </button>
        </div>
      );
    }

    if (!possuiDados) {
      return <LoadingState message="Carregando funcionários..." />;
    }

    if (totalRegistros === 0 && !carregando) {
      return buscaAplicada || filtro !== "todos" ? (
        <EmptyState message="Nenhum funcionário encontrado com a busca e o filtro aplicados." />
      ) : (
        <EmptyState message="Nenhum funcionário cadastrado." />
      );
    }

    return (
      <div className="data-grid-wrapper" aria-busy={carregando}>
        <table className="data-grid">
          <caption className="sr-only">
            Funcionários, página {pagina} de {totalPaginas}
          </caption>
          <thead>
            <tr>
              <CabecalhoOrdenavel
                campo="nome"
                rotulo="Nome"
                ordenacao={ordenacao}
                onOrdenar={onOrdenar}
              />
              <CabecalhoOrdenavel
                campo="cargo"
                rotulo="Cargo"
                ordenacao={ordenacao}
                onOrdenar={onOrdenar}
              />
              <th scope="col">Login</th>
              <th scope="col">Funções</th>
              <th scope="col">Situação</th>
              {possuiAcoes && (
                <th scope="col" className="data-grid-actions-column">
                  Ações
                </th>
              )}
            </tr>
          </thead>
          <tbody>
            {funcionarios.map((funcionario) => {
              const situacao = descreverSituacao(funcionario);
              const ehUsuarioAtual = funcionario.id === funcionarioAtualId;

              return (
                <tr key={funcionario.id}>
                  <td className="data-grid-cell-primary">
                    {funcionario.nome}
                    {ehUsuarioAtual && <span className="employee-you-tag">você</span>}
                  </td>
                  <td>
                    {funcionario.cargo ?? (
                      <span className="data-grid-cell-muted">Não informado</span>
                    )}
                  </td>
                  <td className="data-grid-cell-nowrap">
                    {funcionario.conta?.login ?? (
                      <span className="data-grid-cell-muted">Sem acesso</span>
                    )}
                  </td>
                  <td>
                    {funcionario.conta && funcionario.conta.funcoes.length > 0 ? (
                      <span className="employee-role-chips">
                        {funcionario.conta.funcoes.map((funcao) => (
                          <span className="employee-role-chip" key={funcao}>
                            {funcao}
                          </span>
                        ))}
                      </span>
                    ) : (
                      <span className="data-grid-cell-muted">—</span>
                    )}
                  </td>
                  <td className="data-grid-cell-nowrap">
                    <span className={`employee-status employee-status-${situacao.variante}`}>
                      {situacao.texto}
                    </span>
                  </td>
                  {possuiAcoes && (
                    <td className="data-grid-actions-column">
                      <div className="data-grid-actions">
                        {onEditar && (
                          <button
                            className="client-icon-button"
                            type="button"
                            onClick={() => onEditar(funcionario)}
                            aria-label={`Editar ${funcionario.nome}`}
                            title="Editar dados"
                          >
                            <svg viewBox="0 0 24 24" aria-hidden="true">
                              <path d="m14 5 5 5M4 20l4.5-1 10-10a2.1 2.1 0 0 0-3-3l-10 10L4 20Z" />
                            </svg>
                          </button>
                        )}

                        {onGerenciarAcesso && (
                          <button
                            className="client-icon-button"
                            type="button"
                            onClick={() => onGerenciarAcesso(funcionario)}
                            aria-label={`Gerenciar acesso de ${funcionario.nome}`}
                            title="Acesso e permissões"
                          >
                            <svg viewBox="0 0 24 24" aria-hidden="true">
                              <circle cx="8" cy="15" r="4" />
                              <path d="m10.8 12.2 8.2-8.2M16 7l2.5 2.5M14 9l2 2" />
                            </svg>
                          </button>
                        )}

                        {onAlternarStatus && (
                          <button
                            className={`client-icon-button${funcionario.ativo ? " client-icon-button-danger" : ""}`}
                            type="button"
                            onClick={() => onAlternarStatus(funcionario)}
                            disabled={
                              alterandoStatusId === funcionario.id ||
                              (funcionario.ativo && ehUsuarioAtual)
                            }
                            aria-label={`${funcionario.ativo ? "Desativar" : "Ativar"} ${funcionario.nome}`}
                            title={
                              funcionario.ativo && ehUsuarioAtual
                                ? "Você não pode desativar o seu próprio cadastro"
                                : funcionario.ativo
                                  ? "Desativar funcionário"
                                  : "Ativar funcionário"
                            }
                          >
                            {funcionario.ativo ? (
                              <svg viewBox="0 0 24 24" aria-hidden="true">
                                <circle cx="12" cy="12" r="8.5" />
                                <path d="m6 6 12 12" />
                              </svg>
                            ) : (
                              <svg viewBox="0 0 24 24" aria-hidden="true">
                                <circle cx="12" cy="12" r="8.5" />
                                <path d="m8.5 12.5 2.5 2.5 4.5-5" />
                              </svg>
                            )}
                          </button>
                        )}
                      </div>
                    </td>
                  )}
                </tr>
              );
            })}
          </tbody>
        </table>
      </div>
    );
  }

  return (
    <section className="client-list-section" aria-labelledby="employees-list-title">
      <header className="client-section-heading">
        <div>
          <p className="client-eyebrow">Equipe</p>
          <h2 id="employees-list-title">Funcionários</h2>
          <p className="client-section-description">
            {possuiAcoes
              ? "Consulte a equipe e gerencie o acesso de cada funcionário."
              : "Consulte a equipe e as funções de acesso."}
          </p>
        </div>

        <span className="client-count-badge" aria-live="polite">
          {possuiDados
            ? `${formatarNumero.format(totalRegistros)} ${
                totalRegistros === 1 ? "funcionário encontrado" : "funcionários encontrados"
              }`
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

          <span className="sr-only">Buscar funcionários</span>
          <input
            type="search"
            value={termoBusca}
            maxLength={100}
            onChange={(event) => onBuscaChange(event.target.value)}
            placeholder="Buscar por nome, cargo, login, CPF ou e-mail"
          />
        </label>

        <div className="product-filter-group" aria-label="Filtrar por situação">
          {filtros.map((opcao) => (
            <button
              className={`product-filter-button${filtro === opcao.valor ? " product-filter-button-active" : ""}`}
              type="button"
              key={opcao.valor}
              aria-pressed={filtro === opcao.valor}
              onClick={() => onFiltroChange(opcao.valor)}
            >
              {opcao.rotulo}
            </button>
          ))}
        </div>
      </div>

      {renderizarConteudo()}

      {!erro && (
        <Paginacao
          pagina={pagina}
          totalPaginas={totalPaginas}
          totalRegistros={totalRegistros}
          tamanhoPagina={tamanhoPagina}
          desabilitada={carregando}
          onMudarPagina={onMudarPagina}
        />
      )}
    </section>
  );
}
