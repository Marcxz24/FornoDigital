import { lazy, Suspense, useEffect, useState } from "react";
import {
  Sidebar,
  type AppPage,
} from "../features/dashboard/components/Sidebar";
import { DashboardPage } from "../features/dashboard/pages/DashboardPage";
import { VendasPage } from "../features/vendas/pages/VendasPage";
import { ClientesPage } from "../features/clientes/pages/ClientesPage";
import { CadastrarProdutoPage } from "../features/produtos/pages/CadastrarProdutoPage";
import { ListarProdutosPage } from "../features/produtos/pages/ListarProdutosPage";
import { FuncionariosPage } from "../features/funcionarios/pages/FuncionariosPage";
import { EntregasPage } from "../features/entregas/pages/EntregasPage";
import { EntregadoresPage } from "../features/entregas/pages/EntregadoresPage";
import { FidelidadePage } from "../features/fidelidade/pages/FidelidadePage";
import { OfertasPage } from "../features/ofertas/pages/OfertasPage";
import { CuponsPage } from "../features/cupons/pages/CuponsPage";
import { LoginPage } from "../features/autenticacao/pages/LoginPage";
import { AlterarSenhaPage } from "../features/autenticacao/pages/AlterarSenhaPage";
import { useAutenticacao } from "../features/autenticacao/hooks/useAutenticacao";
import type { SessaoUsuario } from "../features/autenticacao/types/autenticacao";
import {
  obterPaginaInicial,
  podeAcessarPagina,
} from "../features/autenticacao/utils/permissoes";
import { LoadingState } from "../shared/components/LoadingState";
import { notificar } from "../shared/utils/notificacoes";
import "../styles/global.css";

/**
 * A tela de indicadores (e a biblioteca de gráficos) só é baixada
 * quando a pessoa abre a tela, mantendo o carregamento inicial leve.
 */
const IndicadoresPage = lazy(() =>
  import("../features/indicadores/pages/IndicadoresPage").then((modulo) => ({
    default: modulo.IndicadoresPage,
  })),
);

/**
 * Define os temas visuais disponíveis para a aplicação.
 */
type Theme = "light" | "dark";

/**
 * Chave usada para salvar a preferência de tema no navegador.
 */
const THEME_STORAGE_KEY = "fornodigital-theme";

/**
 * Componente raiz que mantém o tema e decide o que exibir conforme a sessão:
 * verificação da sessão, login, troca obrigatória de senha ou o sistema.
 */
export default function App() {
  const [theme, setTheme] = useState<Theme>(() => {
    const savedTheme = window.localStorage.getItem(THEME_STORAGE_KEY);

    return savedTheme === "dark" ? "dark" : "light";
  });

  const { sessao, carregando } = useAutenticacao();

  /**
   * Salva a preferência de tema sempre que ela mudar.
   */
  useEffect(() => {
    window.localStorage.setItem(THEME_STORAGE_KEY, theme);
  }, [theme]);

  /**
   * Alterna o tema atual entre claro e escuro.
   */
  function toggleTheme() {
    setTheme((currentTheme) =>
      currentTheme === "light" ? "dark" : "light",
    );
  }

  if (carregando) {
    return (
      <div className={`app-shell theme-${theme}`}>
        <div className="auth-loading">
          <LoadingState message="Verificando a sessão..." />
        </div>
      </div>
    );
  }

  if (!sessao) {
    return (
      <div className={`app-shell theme-${theme}`}>
        <LoginPage theme={theme} onToggleTheme={toggleTheme} />
      </div>
    );
  }

  if (sessao.deveTrocarSenha) {
    return (
      <div className={`app-shell theme-${theme}`}>
        <AlterarSenhaPage obrigatoria />
      </div>
    );
  }

  return (
    <AreaAutenticada
      key={sessao.funcionarioId}
      sessao={sessao}
      theme={theme}
      onToggleTheme={toggleTheme}
    />
  );
}

interface AreaAutenticadaProps {
  sessao: SessaoUsuario;
  theme: Theme;
  onToggleTheme: () => void;
}

/**
 * Layout do sistema para quem está autenticado. Mantém a página ativa e
 * só abre as telas permitidas pelas funções da conta; a API valida as
 * permissões novamente em cada requisição.
 */
function AreaAutenticada({ sessao, theme, onToggleTheme }: AreaAutenticadaProps) {
  const [paginaSolicitada, setPaginaSolicitada] = useState<AppPage>(() =>
    obterPaginaInicial(sessao),
  );

  // Se as permissões mudarem, uma tela que deixou de ser permitida volta para a inicial.
  const paginaAtiva = podeAcessarPagina(sessao, paginaSolicitada)
    ? paginaSolicitada
    : obterPaginaInicial(sessao);

  /**
   * Abre a tela pedida quando a sessão tem permissão; caso contrário, avisa a pessoa.
   */
  function navegar(pagina: AppPage) {
    if (!podeAcessarPagina(sessao, pagina)) {
      void notificar("warning", "Você não tem permissão para acessar esta área.");
      return;
    }

    setPaginaSolicitada(pagina);
  }

  return (
    <div className={`app-shell theme-${theme}`}>
      <Sidebar
        paginaAtiva={paginaAtiva}
        onNavigate={navegar}
        podeAcessar={(pagina) => podeAcessarPagina(sessao, pagina)}
      />

      {paginaAtiva === "dashboard" ? (
        <DashboardPage
          theme={theme}
          onToggleTheme={onToggleTheme}
        />
      ) : paginaAtiva === "indicadores" ? (
        <Suspense fallback={<LoadingState message="Carregando indicadores..." />}>
          <IndicadoresPage
            theme={theme}
            onToggleTheme={onToggleTheme}
          />
        </Suspense>
      ) : paginaAtiva === "registrar-venda" ||
        paginaAtiva === "visualizar-vendas" ? (
        <VendasPage
          theme={theme}
          onToggleTheme={onToggleTheme}
          modo={paginaAtiva}
          onNavigate={navegar}
        />
      ) : paginaAtiva === "cadastrar-cliente" ||
        paginaAtiva === "listar-clientes" ? (
        <ClientesPage
          key={paginaAtiva}
          paginaAtiva={paginaAtiva}
          onNavigate={navegar}
        />
      ) : paginaAtiva === "cadastrar-funcionario" ||
        paginaAtiva === "listar-funcionarios" ? (
        <FuncionariosPage
          key={paginaAtiva}
          paginaAtiva={paginaAtiva}
          onNavigate={navegar}
        />
      ) : paginaAtiva === "entregas" ? (
        <EntregasPage />
      ) : paginaAtiva === "entregadores" ? (
        <EntregadoresPage />
      ) : paginaAtiva === "fidelidade" ? (
        <FidelidadePage />
      ) : paginaAtiva === "ofertas" ? (
        <OfertasPage />
      ) : paginaAtiva === "cupons" ? (
        <CuponsPage />
      ) : paginaAtiva === "alterar-senha" ? (
        <AlterarSenhaPage
          obrigatoria={false}
          onConcluir={() => setPaginaSolicitada(obterPaginaInicial(sessao))}
          onCancelar={() => setPaginaSolicitada(obterPaginaInicial(sessao))}
        />
      ) : paginaAtiva === "cadastrar-produto" ? (
        <CadastrarProdutoPage
          key={paginaAtiva}
          theme={theme}
          onToggleTheme={onToggleTheme}
          onNavigate={navegar}
        />
      ) : (
        <ListarProdutosPage
          key={paginaAtiva}
          theme={theme}
          onToggleTheme={onToggleTheme}
          onNavigate={navegar}
        />
      )}
    </div>
  );
}