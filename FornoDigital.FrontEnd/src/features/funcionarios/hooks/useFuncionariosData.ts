import { useState } from "react";
import {
  alterarStatusFuncionario,
  cadastrarFuncionario,
  criarContaFuncionario,
  definirFuncoesFuncionario,
  editarFuncionario,
  listarFuncionariosPaginado,
  redefinirSenhaFuncionario,
} from "../../../infrastructure/api/funcionariosApi";
import { useListagemPaginada } from "../../../shared/hooks/useListagemPaginada";
import type { FuncaoAcesso } from "../../autenticacao/types/autenticacao";
import type {
  CadastrarFuncionarioRequest,
  ContaAcessoRequest,
  FiltroFuncionario,
  Funcionario,
  FuncionarioDadosRequest,
  OrdenacaoFuncionario,
} from "../types/funcionario";

interface OpcoesFuncionariosData {
  /** Quando falso, a listagem paginada não é consultada (por exemplo, na tela de cadastro). */
  carregarLista?: boolean;
}

/**
 * Coordena a listagem paginada de funcionários e as operações de cadastro,
 * edição, situação e conta de acesso. Após cada operação concluída,
 * a página atual da listagem é consultada novamente.
 */
export function useFuncionariosData({
  carregarLista = true,
}: OpcoesFuncionariosData = {}) {
  const lista = useListagemPaginada<
    Funcionario,
    OrdenacaoFuncionario,
    FiltroFuncionario
  >({
    carregar: listarFuncionariosPaginado,
    ordenacaoInicial: { campo: "nome", direcao: "asc" },
    filtroInicial: "ativos",
    mensagemErroPadrao: "Ocorreu um erro inesperado ao carregar os funcionários.",
    habilitado: carregarLista,
  });
  const { recarregar } = lista;
  const [salvando, setSalvando] = useState(false);
  const [alterandoStatusId, setAlterandoStatusId] = useState<string | null>(
    null,
  );

  /**
   * Executa uma operação de escrita marcando o formulário como ocupado
   * e atualiza a listagem quando ela termina com sucesso.
   * Em caso de falha, propaga o erro para a página notificar.
   */
  async function salvar<T>(operacao: () => Promise<T>): Promise<T> {
    setSalvando(true);

    try {
      const resultado = await operacao();
      recarregar();

      return resultado;
    } finally {
      setSalvando(false);
    }
  }

  /**
   * Ativa ou desativa um funcionário e atualiza a página exibida.
   */
  async function alterarStatus(id: string, ativo: boolean): Promise<Funcionario> {
    setAlterandoStatusId(id);

    try {
      const funcionario = await alterarStatusFuncionario(id, ativo);
      recarregar();

      return funcionario;
    } finally {
      setAlterandoStatusId(null);
    }
  }

  return {
    lista,
    salvando,
    alterandoStatusId,
    cadastrar: (request: CadastrarFuncionarioRequest) =>
      salvar(() => cadastrarFuncionario(request)),
    atualizar: (id: string, request: FuncionarioDadosRequest) =>
      salvar(() => editarFuncionario(id, request)),
    criarConta: (id: string, request: ContaAcessoRequest) =>
      salvar(() => criarContaFuncionario(id, request)),
    definirFuncoes: (id: string, funcoes: FuncaoAcesso[]) =>
      salvar(() => definirFuncoesFuncionario(id, funcoes)),
    redefinirSenha: (id: string, novaSenha: string) =>
      salvar(() => redefinirSenhaFuncionario(id, novaSenha)),
    alterarStatus,
  };
}
