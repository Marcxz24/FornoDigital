import { useState } from "react";
import { useAutenticacao } from "../../autenticacao/hooks/useAutenticacao";
import type { FuncaoAcesso } from "../../autenticacao/types/autenticacao";
import {
  confirmarAcao,
  notificar,
} from "../../../shared/utils/notificacoes";
import { AcessoFuncionarioPanel } from "../components/AcessoFuncionarioPanel";
import { FuncionarioForm } from "../components/FuncionarioForm";
import { ListaFuncionarios } from "../components/ListaFuncionarios";
import { useFuncionariosData } from "../hooks/useFuncionariosData";
import type {
  CadastrarFuncionarioRequest,
  ContaAcessoRequest,
  Funcionario,
} from "../types/funcionario";

type PaginaFuncionarios = "cadastrar-funcionario" | "listar-funcionarios";

type ModoPainel = "fechado" | "novo" | "editar" | "acesso";

interface FuncionariosPageProps {
  paginaAtiva: PaginaFuncionarios;
  onNavigate: (pagina: PaginaFuncionarios) => void;
}

/**
 * Extrai a mensagem de erro recebida da API.
 */
function mensagemErro(error: unknown, padrao: string): string {
  return error instanceof Error ? error.message : padrao;
}

/**
 * Coordena a tela de funcionários: listagem, cadastro, edição, situação e acesso.
 * Gerentes visualizam a lista sem ações; somente administradores fazem alterações.
 */
export function FuncionariosPage({ paginaAtiva, onNavigate }: FuncionariosPageProps) {
  const { sessao, possuiPermissao } = useAutenticacao();
  const podeGerenciar = possuiPermissao("GerenciarFuncionarios");

  const {
    lista,
    salvando,
    alterandoStatusId,
    cadastrar,
    atualizar,
    criarConta,
    definirFuncoes,
    redefinirSenha,
    alterarStatus,
  } = useFuncionariosData({ carregarLista: paginaAtiva === "listar-funcionarios" });

  const [modo, setModo] = useState<ModoPainel>(
    paginaAtiva === "cadastrar-funcionario" && podeGerenciar ? "novo" : "fechado",
  );
  const [selecionado, setSelecionado] = useState<Funcionario | null>(null);
  // Muda a cada operação de acesso concluída para recriar o painel com os dados novos.
  const [versaoAcesso, setVersaoAcesso] = useState(0);

  function abrir(novoModo: ModoPainel, funcionario: Funcionario | null) {
    setSelecionado(funcionario);
    setModo(novoModo);
  }

  /**
   * Fecha o painel; se o cadastro foi aberto pelo menu, volta para a listagem.
   */
  function fecharPainel() {
    setModo("fechado");
    setSelecionado(null);

    if (paginaAtiva === "cadastrar-funcionario") {
      onNavigate("listar-funcionarios");
    }
  }

  /**
   * Executa o cadastro ou a edição e notifica falhas da API.
   */
  async function salvarFuncionario(
    request: CadastrarFuncionarioRequest,
  ): Promise<Funcionario> {
    try {
      if (modo === "editar" && selecionado) {
        // A edição altera somente os dados cadastrais; a conta tem operações próprias.
        return await atualizar(selecionado.id, {
          nome: request.nome,
          cpf: request.cpf,
          telefone: request.telefone,
          email: request.email,
          cargo: request.cargo,
          dataContratacao: request.dataContratacao,
        });
      }

      return await cadastrar(request);
    } catch (error: unknown) {
      void notificar("error", mensagemErro(error, "Não foi possível salvar o funcionário."));
      throw error;
    }
  }

  function concluirSalvamento(funcionario: Funcionario) {
    const acao = modo === "editar" ? "atualizado" : "cadastrado";

    void notificar("success", `Funcionário ${funcionario.nome} ${acao} com sucesso.`);
    setModo("fechado");
    setSelecionado(null);
    onNavigate("listar-funcionarios");
  }

  /**
   * Executa uma operação de acesso, notifica o resultado e atualiza o painel.
   */
  async function executarAcesso(
    operacao: () => Promise<Funcionario | void>,
    mensagemSucesso: string,
    mensagemFalha: string,
  ) {
    try {
      const atualizado = await operacao();

      if (atualizado) {
        setSelecionado(atualizado);
      }

      setVersaoAcesso((atual) => atual + 1);
      void notificar("success", mensagemSucesso);
    } catch (error: unknown) {
      void notificar("error", mensagemErro(error, mensagemFalha));
      throw error;
    }
  }

  function criarContaSelecionado(request: ContaAcessoRequest) {
    const funcionario = selecionado!;

    return executarAcesso(
      () => criarConta(funcionario.id, request),
      `Conta de acesso de ${funcionario.nome} criada.`,
      "Não foi possível criar a conta de acesso.",
    );
  }

  function definirFuncoesSelecionado(funcoes: FuncaoAcesso[]) {
    const funcionario = selecionado!;

    return executarAcesso(
      () => definirFuncoes(funcionario.id, funcoes),
      `Funções de ${funcionario.nome} atualizadas.`,
      "Não foi possível atualizar as funções.",
    );
  }

  async function redefinirSenhaSelecionado(novaSenha: string) {
    const funcionario = selecionado!;
    const confirmou = await confirmarAcao(
      "Redefinir senha?",
      `A senha de ${funcionario.nome} será substituída pela senha temporária e as sessões abertas serão encerradas.`,
    );

    if (!confirmou) {
      return;
    }

    await executarAcesso(
      async () => {
        await redefinirSenha(funcionario.id, novaSenha);

        // Atualiza a situação da conta exibida (troca de senha pendente, desbloqueio).
        return {
          ...funcionario,
          conta: funcionario.conta && {
            ...funcionario.conta,
            bloqueada: false,
            deveTrocarSenha: true,
          },
        };
      },
      `Senha de ${funcionario.nome} redefinida. Repasse a senha temporária ao funcionário.`,
      "Não foi possível redefinir a senha.",
    );
  }

  /**
   * Pede confirmação e ativa ou desativa o funcionário.
   */
  async function alternarStatus(funcionario: Funcionario) {
    const desativar = funcionario.ativo;
    const confirmou = await confirmarAcao(
      desativar ? "Desativar funcionário?" : "Ativar funcionário?",
      desativar
        ? `${funcionario.nome} não conseguirá mais entrar no sistema e as sessões abertas serão encerradas. O histórico de operações é mantido.`
        : `${funcionario.nome} poderá voltar a entrar no sistema com a conta existente.`,
    );

    if (!confirmou) {
      return;
    }

    try {
      await alterarStatus(funcionario.id, !desativar);
      void notificar(
        "success",
        `Funcionário ${funcionario.nome} ${desativar ? "desativado" : "ativado"}.`,
      );
    } catch (error: unknown) {
      void notificar("error", mensagemErro(error, "Não foi possível alterar a situação."));
    }
  }

  const tituloPainel =
    modo === "novo"
      ? "Cadastrar funcionário"
      : modo === "editar"
        ? "Editar funcionário"
        : `Acesso de ${selecionado?.nome ?? ""}`;

  return (
    <main className="page-content clients-page employees-page">
      <header className="page-header clients-page-header">
        <div className="brand-mark" aria-hidden="true">
          <img className="brand-mark-image" src="/branding/forno-digital-icon.png" alt="" />
        </div>

        <div className="dashboard-heading">
          <p className="client-eyebrow">Equipe</p>
          <h1>Funcionários</h1>
          <p className="page-subtitle">
            Cadastre a equipe e controle quem acessa cada área do sistema.
          </p>
        </div>

        {podeGerenciar && paginaAtiva === "listar-funcionarios" && modo === "fechado" && (
          <button
            className="client-primary-button"
            type="button"
            onClick={() => abrir("novo", null)}
          >
            <span aria-hidden="true">+</span>
            Cadastrar funcionário
          </button>
        )}
      </header>

      {modo !== "fechado" && (
        <section className="client-form-panel">
          <header className="client-section-heading">
            <div>
              <p className="client-eyebrow">
                {modo === "novo"
                  ? "Novo registro"
                  : modo === "editar"
                    ? "Atualização"
                    : "Acesso e permissões"}
              </p>
              <h2>{tituloPainel}</h2>
            </div>

            <button
              className="client-secondary-button"
              type="button"
              onClick={fecharPainel}
              disabled={salvando}
            >
              {modo === "acesso" ? "Voltar" : "Cancelar"}
            </button>
          </header>

          {modo === "acesso" && selecionado ? (
            <AcessoFuncionarioPanel
              key={`${selecionado.id}-${versaoAcesso}`}
              funcionario={selecionado}
              ehUsuarioAtual={selecionado.id === sessao?.funcionarioId}
              salvando={salvando}
              onCriarConta={criarContaSelecionado}
              onDefinirFuncoes={definirFuncoesSelecionado}
              onRedefinirSenha={redefinirSenhaSelecionado}
            />
          ) : (
            <FuncionarioForm
              funcionario={modo === "editar" ? selecionado : null}
              salvando={salvando}
              onSubmit={salvarFuncionario}
              onSuccess={concluirSalvamento}
              onCancel={fecharPainel}
            />
          )}
        </section>
      )}

      {paginaAtiva === "listar-funcionarios" && modo === "fechado" && (
        <ListaFuncionarios
          funcionarios={lista.itens}
          totalRegistros={lista.totalRegistros}
          pagina={lista.pagina}
          totalPaginas={lista.totalPaginas}
          tamanhoPagina={lista.tamanhoPagina}
          possuiDados={lista.possuiDados}
          carregando={lista.carregando}
          erro={lista.erro}
          termoBusca={lista.termoBusca}
          buscaAplicada={lista.buscaAplicada}
          filtro={lista.filtro ?? "todos"}
          ordenacao={lista.ordenacao}
          alterandoStatusId={alterandoStatusId}
          funcionarioAtualId={sessao?.funcionarioId ?? ""}
          onBuscaChange={lista.alterarBusca}
          onFiltroChange={lista.alterarFiltro}
          onOrdenar={lista.ordenarPor}
          onMudarPagina={lista.irParaPagina}
          onRecarregar={lista.recarregar}
          onEditar={podeGerenciar ? (funcionario) => abrir("editar", funcionario) : undefined}
          onGerenciarAcesso={
            podeGerenciar ? (funcionario) => abrir("acesso", funcionario) : undefined
          }
          onAlternarStatus={podeGerenciar ? alternarStatus : undefined}
        />
      )}
    </main>
  );
}
