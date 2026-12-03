import type { AppPage } from "../../dashboard/components/Sidebar";
import type { Permissao, SessaoUsuario } from "../types/autenticacao";

/**
 * Permissão necessária para abrir cada tela. null indica uma tela disponível
 * para qualquer pessoa autenticada. Esconder uma tela é apenas conveniência:
 * a API recusa (403) qualquer ação sem a permissão correspondente.
 */
const PERMISSAO_POR_PAGINA: Record<AppPage, Permissao | null> = {
  dashboard: "VisualizarIndicadores",
  indicadores: "VisualizarIndicadores",
  "registrar-venda": "OperarVendas",
  "visualizar-vendas": "OperarVendas",
  "cadastrar-cliente": "EditarClientes",
  "listar-clientes": "ConsultarClientes",
  "cadastrar-produto": "EditarProdutos",
  "listar-produtos": "ConsultarProdutos",
  "cadastrar-funcionario": "GerenciarFuncionarios",
  "listar-funcionarios": "ConsultarFuncionarios",
  entregas: "ConsultarEntregas",
  entregadores: "GerenciarEntregadores",
  fidelidade: "ConsultarFidelidade",
  ofertas: "ConsultarOfertas",
  cupons: "GerenciarCupons",
  "alterar-senha": null,
};

/**
 * Ordem de preferência da tela aberta após o login: cada função começa
 * na primeira tela que pode acessar (Caixa → vendas, Estoquista → produtos).
 */
const ORDEM_PAGINA_INICIAL: AppPage[] = [
  "dashboard",
  "registrar-venda",
  "listar-produtos",
  "listar-clientes",
  "listar-funcionarios",
];

/**
 * Informa se a sessão pode abrir a tela.
 */
export function podeAcessarPagina(
  sessao: SessaoUsuario,
  pagina: AppPage,
): boolean {
  const permissao = PERMISSAO_POR_PAGINA[pagina];

  return permissao === null || sessao.permissoes.includes(permissao);
}

/**
 * Retorna a primeira tela que a sessão pode abrir.
 * Sem nenhuma permissão, abre a troca de senha (sempre disponível).
 */
export function obterPaginaInicial(sessao: SessaoUsuario): AppPage {
  return (
    ORDEM_PAGINA_INICIAL.find((pagina) => podeAcessarPagina(sessao, pagina)) ??
    "alterar-senha"
  );
}
