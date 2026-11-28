import type { FuncaoAcesso } from "../../features/autenticacao/types/autenticacao";
import type {
  CadastrarFuncionarioRequest,
  ContaAcessoRequest,
  FiltroFuncionario,
  Funcionario,
  FuncionarioDadosRequest,
  OrdenacaoFuncionario,
} from "../../features/funcionarios/types/funcionario";
import type {
  ParametrosListagem,
  ResultadoPaginado,
} from "../../shared/types/paginacao";
import { montarQueryString } from "../../shared/utils/paginacao";
import {
  getJson,
  patchJson,
  postJson,
  postNoContent,
  putJson,
} from "./httpClient";

/**
 * Monta a rota de um funcionário específico.
 */
function rotaFuncionario(id: string, complemento = ""): string {
  return `/api/funcionarios/${encodeURIComponent(id)}${complemento}`;
}

/**
 * Busca uma página de funcionários. Busca, filtro, ordenação e paginação
 * são executados pela API no banco de dados.
 */
export function listarFuncionariosPaginado(
  parametros: ParametrosListagem<OrdenacaoFuncionario, FiltroFuncionario>,
): Promise<ResultadoPaginado<Funcionario>> {
  const query = montarQueryString({
    page: parametros.pagina,
    pageSize: parametros.tamanhoPagina,
    search: parametros.busca,
    status: parametros.filtro,
    sortBy: parametros.ordenacao.campo,
    sortDirection: parametros.ordenacao.direcao,
  });

  return getJson<ResultadoPaginado<Funcionario>>(`/api/funcionarios${query}`);
}

/**
 * Cadastra um funcionário e, quando informada, a conta de acesso.
 */
export function cadastrarFuncionario(
  request: CadastrarFuncionarioRequest,
): Promise<Funcionario> {
  return postJson<CadastrarFuncionarioRequest, Funcionario>(
    "/api/funcionarios/cadastrar",
    request,
  );
}

/**
 * Edita os dados cadastrais de um funcionário.
 */
export function editarFuncionario(
  id: string,
  request: FuncionarioDadosRequest,
): Promise<Funcionario> {
  return putJson<FuncionarioDadosRequest, Funcionario>(
    rotaFuncionario(id, "/editar"),
    request,
  );
}

/**
 * Ativa ou desativa um funcionário.
 */
export function alterarStatusFuncionario(
  id: string,
  ativo: boolean,
): Promise<Funcionario> {
  return patchJson<{ ativo: boolean }, Funcionario>(
    rotaFuncionario(id, "/status"),
    { ativo },
  );
}

/**
 * Cria a conta de acesso de um funcionário que ainda não possui conta.
 */
export function criarContaFuncionario(
  id: string,
  request: ContaAcessoRequest,
): Promise<Funcionario> {
  return postJson<ContaAcessoRequest, Funcionario>(
    rotaFuncionario(id, "/conta"),
    request,
  );
}

/**
 * Substitui as funções de acesso de um funcionário.
 */
export function definirFuncoesFuncionario(
  id: string,
  funcoes: FuncaoAcesso[],
): Promise<Funcionario> {
  return putJson<{ funcoes: FuncaoAcesso[] }, Funcionario>(
    rotaFuncionario(id, "/funcoes"),
    { funcoes },
  );
}

/**
 * Define uma senha temporária para outro funcionário.
 */
export function redefinirSenhaFuncionario(
  id: string,
  novaSenha: string,
): Promise<void> {
  return postNoContent(rotaFuncionario(id, "/redefinir-senha"), { novaSenha });
}
