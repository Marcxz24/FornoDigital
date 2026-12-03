import { useCallback, useEffect, useState, type FormEvent } from "react";
import {
  alterarStatusEntregador,
  cadastrarEntregador,
  editarEntregador,
  listarEntregadores,
} from "../../../infrastructure/api/entregasApi";
import { CabecalhoPagina } from "../../../shared/components/CabecalhoPagina";
import { EmptyState } from "../../../shared/components/EmptyState";
import { ErrorState } from "../../../shared/components/ErrorState";
import { LoadingState } from "../../../shared/components/LoadingState";
import { confirmarAcao, notificar } from "../../../shared/utils/notificacoes";
import type { Entregador } from "../types/entrega";

interface Estado {
  dados: Entregador[] | null;
  erro: string | null;
}

/**
 * Cadastro de entregadores (sem acesso ao sistema). Entregadores não são excluídos:
 * são desativados, preservando o histórico das entregas.
 */
export function EntregadoresPage() {
  const [estado, setEstado] = useState<Estado>({ dados: null, erro: null });
  const [versao, setVersao] = useState(0);
  const [editando, setEditando] = useState<Entregador | null>(null);
  const [formAberto, setFormAberto] = useState(false);
  const [nome, setNome] = useState("");
  const [telefone, setTelefone] = useState("");
  const [salvando, setSalvando] = useState(false);

  useEffect(() => {
    let ativo = true;

    listarEntregadores().then(
      (dados) => ativo && setEstado({ dados, erro: null }),
      (error: unknown) =>
        ativo &&
        setEstado({
          dados: null,
          erro: error instanceof Error ? error.message : "Não foi possível carregar os entregadores.",
        }),
    );

    return () => {
      ativo = false;
    };
  }, [versao]);

  const abrir = useCallback((entregador: Entregador | null) => {
    setEditando(entregador);
    setNome(entregador?.nome ?? "");
    setTelefone(entregador?.telefone ?? "");
    setFormAberto(true);
  }, []);

  function fechar() {
    setFormAberto(false);
    setEditando(null);
  }

  async function salvar(evento: FormEvent<HTMLFormElement>) {
    evento.preventDefault();

    if (!nome.trim()) {
      void notificar("warning", "Informe o nome do entregador.");
      return;
    }

    setSalvando(true);

    try {
      const request = { nome: nome.trim(), telefone: telefone.trim() || null };
      const salvo = editando ? await editarEntregador(editando.id, request) : await cadastrarEntregador(request);

      void notificar("success", `Entregador ${salvo.nome} ${editando ? "atualizado" : "cadastrado"}.`);
      fechar();
      setVersao((atual) => atual + 1);
    } catch (error: unknown) {
      void notificar("error", error instanceof Error ? error.message : "Não foi possível salvar o entregador.");
    } finally {
      setSalvando(false);
    }
  }

  async function alternarStatus(entregador: Entregador) {
    const confirmou = await confirmarAcao(
      entregador.ativo ? "Desativar entregador?" : "Ativar entregador?",
      entregador.ativo
        ? `${entregador.nome} não poderá receber novas entregas. As entregas já atribuídas não mudam.`
        : `${entregador.nome} voltará a receber entregas.`,
    );

    if (!confirmou) {
      return;
    }

    try {
      await alterarStatusEntregador(entregador.id, !entregador.ativo);
      void notificar("success", `Entregador ${entregador.nome} ${entregador.ativo ? "desativado" : "ativado"}.`);
      setVersao((atual) => atual + 1);
    } catch (error: unknown) {
      void notificar("error", error instanceof Error ? error.message : "Não foi possível alterar a situação.");
    }
  }

  return (
    <main className="page-content clients-page delivery-page">
      <CabecalhoPagina
        secao="Logística"
        titulo="Entregadores"
        descricao="Cadastre quem faz as entregas. Entregadores não possuem acesso ao sistema."
        acoes={
          !formAberto && (
            <button className="client-primary-button" type="button" onClick={() => abrir(null)}>
              <span aria-hidden="true">+</span>
              Cadastrar entregador
            </button>
          )
        }
      />

      {formAberto && (
        <section className="client-form-panel">
          <form className="client-form" onSubmit={salvar} noValidate>
            <header className="client-section-heading">
              <div>
                <p className="client-eyebrow">{editando ? "Atualização" : "Novo registro"}</p>
                <h2>{editando ? "Editar entregador" : "Cadastrar entregador"}</h2>
              </div>
            </header>

            <div className="client-form-grid">
              <label className="client-form-field">
                Nome <span aria-hidden="true">*</span>
                <input value={nome} maxLength={100} onChange={(evento) => setNome(evento.target.value)} required />
              </label>
              <label className="client-form-field">
                Telefone <span className="client-field-optional">(opcional)</span>
                <input
                  value={telefone}
                  type="tel"
                  maxLength={20}
                  onChange={(evento) => setTelefone(evento.target.value)}
                />
              </label>
            </div>

            <div className="client-form-actions">
              <button className="client-secondary-button" type="button" onClick={fechar} disabled={salvando}>
                Cancelar
              </button>
              <button className="client-primary-button" type="submit" disabled={salvando}>
                {salvando ? "Salvando..." : "Salvar"}
              </button>
            </div>
          </form>
        </section>
      )}

      <section className="client-list-section" aria-label="Entregadores">
        {estado.erro ? (
          <ErrorState message={estado.erro} />
        ) : estado.dados === null ? (
          <LoadingState message="Carregando entregadores..." />
        ) : estado.dados.length === 0 ? (
          <EmptyState message="Nenhum entregador cadastrado." />
        ) : (
          <div className="data-grid-wrapper">
            <table className="data-grid">
              <thead>
                <tr>
                  <th scope="col">Nome</th>
                  <th scope="col">Telefone</th>
                  <th scope="col">Situação</th>
                  <th scope="col" className="data-grid-actions-column">
                    Ações
                  </th>
                </tr>
              </thead>
              <tbody>
                {estado.dados.map((entregador) => (
                  <tr key={entregador.id}>
                    <td className="data-grid-cell-primary">{entregador.nome}</td>
                    <td>{entregador.telefone ?? <span className="data-grid-cell-muted">Não informado</span>}</td>
                    <td>
                      <span className={`employee-status employee-status-${entregador.ativo ? "ativo" : "inativo"}`}>
                        {entregador.ativo ? "Ativo" : "Inativo"}
                      </span>
                    </td>
                    <td className="data-grid-actions-column">
                      <div className="data-grid-actions">
                        <button
                          className="client-icon-button"
                          type="button"
                          onClick={() => abrir(entregador)}
                          aria-label={`Editar ${entregador.nome}`}
                          title="Editar"
                        >
                          <svg viewBox="0 0 24 24" aria-hidden="true">
                            <path d="m14 5 5 5M4 20l4.5-1 10-10a2.1 2.1 0 0 0-3-3l-10 10L4 20Z" />
                          </svg>
                        </button>
                        <button
                          className={`client-icon-button${entregador.ativo ? " client-icon-button-danger" : ""}`}
                          type="button"
                          onClick={() => void alternarStatus(entregador)}
                          aria-label={`${entregador.ativo ? "Desativar" : "Ativar"} ${entregador.nome}`}
                          title={entregador.ativo ? "Desativar" : "Ativar"}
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
        )}
      </section>
    </main>
  );
}
