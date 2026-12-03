import { useState, type ReactNode } from "react";
import { useAutenticacao } from "../../autenticacao/hooks/useAutenticacao";
import { confirmarAcao, notificar } from "../../../shared/utils/notificacoes";

export type AppPage =
  | "dashboard"
  | "registrar-venda"
  | "visualizar-vendas"
  | "cadastrar-cliente"
  | "listar-clientes"
  | "cadastrar-produto"
  | "listar-produtos"
  | "indicadores"
  | "cadastrar-funcionario"
  | "listar-funcionarios"
  | "entregas"
  | "entregadores"
  | "fidelidade"
  | "ofertas"
  | "cupons"
  | "alterar-senha";

interface SidebarProps {
  paginaAtiva: AppPage;
  onNavigate: (pagina: AppPage) => void;
  /**
   * Informa se a sessão pode abrir a tela. Itens sem permissão não são exibidos;
   * a API continua validando cada ação.
   */
  podeAcessar: (pagina: AppPage) => boolean;
}

interface NavigationChild {
  label: string;
  href: string;
  page: AppPage;
}

interface NavigationItem {
  label: string;
  href: string;
  icon: ReactNode;
  active: boolean;
  page?: AppPage;
  children?: NavigationChild[];
}

/**
 * Configuração dos itens e subitens exibidos na navegação lateral.
 */
const navigationItems: NavigationItem[] = [
  {
    label: "Visão geral",
    href: "#",
    page: "dashboard",
    icon: (
      <svg viewBox="0 0 24 24" aria-hidden="true">
        <rect x="3.5" y="3.5" width="7" height="7" rx="1.5" />
        <rect x="13.5" y="3.5" width="7" height="7" rx="1.5" />
        <rect x="3.5" y="13.5" width="7" height="7" rx="1.5" />
        <rect x="13.5" y="13.5" width="7" height="7" rx="1.5" />
      </svg>
    ),
    active: true,
  },
  {
    label: "Indicadores",
    href: "#indicadores",
    page: "indicadores",
    icon: (
      <svg viewBox="0 0 24 24" aria-hidden="true">
        <path d="M4 20V4" />
        <path d="M4 20h16" />
        <path d="m7 15 4-4 3 3 5-6" />
      </svg>
    ),
    active: false,
  },
  {
    label: "Vendas",
    href: "#sales",
    icon: (
      <svg viewBox="0 0 24 24" aria-hidden="true">
        <path d="M4 4h16v16H4z" />
        <path d="M8 8h8M8 12h8M8 16h4" />
      </svg>
    ),
    active: false,
    children: [
      {
        label: "Registrar Venda",
        href: "#sales-register",
        page: "registrar-venda",
      },
      {
        label: "Visualizar Vendas",
        href: "#sales-list",
        page: "visualizar-vendas",
      },
    ],
  },
  {
    label: "Entregas",
    href: "#deliveries",
    icon: (
      <svg viewBox="0 0 24 24" aria-hidden="true">
        <path d="M3 6h11v10H3z" />
        <path d="M14 10h4l3 3v3h-7" />
        <circle cx="7" cy="17.5" r="1.8" />
        <circle cx="17" cy="17.5" r="1.8" />
      </svg>
    ),
    active: false,
    children: [
      {
        label: "Acompanhar Entregas",
        href: "#deliveries-list",
        page: "entregas",
      },
      {
        label: "Entregadores",
        href: "#couriers",
        page: "entregadores",
      },
    ],
  },
  {
    label: "Promoções",
    href: "#promotions",
    icon: (
      <svg viewBox="0 0 24 24" aria-hidden="true">
        <path d="M3.5 12.5 12 4h8v8l-8.5 8.5a1.4 1.4 0 0 1-2 0l-6-6a1.4 1.4 0 0 1 0-2Z" />
        <circle cx="16" cy="8" r="1.4" />
      </svg>
    ),
    active: false,
    children: [
      {
        label: "Ofertas do Dia",
        href: "#offers",
        page: "ofertas",
      },
      {
        label: "Cupons",
        href: "#coupons",
        page: "cupons",
      },
    ],
  },
  {
    label: "Clientes",
    href: "#clients",
    icon: (
      <svg viewBox="0 0 24 24" aria-hidden="true">
        <path d="M16 20v-1.5a4 4 0 0 0-4-4H7a4 4 0 0 0-4 4V20" />
        <circle cx="9.5" cy="7" r="4" />
        <path d="M17 11a4 4 0 0 0 0-8" />
        <path d="M21 20v-1.5a4 4 0 0 0-3-3.87" />
      </svg>
    ),
    active: false,
    children: [
      {
        label: "Cadastrar Cliente",
        href: "#clients-register",
        page: "cadastrar-cliente",
      },
      {
        label: "Listar Clientes",
        href: "#clients-list",
        page: "listar-clientes",
      },
    ],
  },
  {
    label: "Fidelidade",
    href: "#loyalty",
    page: "fidelidade",
    icon: (
      <svg viewBox="0 0 24 24" aria-hidden="true">
        <path d="m12 3.5 2.6 5.3 5.9.9-4.3 4.1 1 5.8-5.2-2.7-5.2 2.7 1-5.8-4.3-4.1 5.9-.9L12 3.5Z" />
      </svg>
    ),
    active: false,
  },
  {
    label: "Produtos",
    href: "#products",
    icon: (
      <svg viewBox="0 0 24 24" aria-hidden="true">
        <path d="m12 3 8.5 4.5v9L12 21l-8.5-4.5v-9L12 3Z" />
        <path d="m3.8 7.7 8.2 4.5 8.2-4.5" />
        <path d="M12 12.2V21" />
      </svg>
    ),
    active: false,
    children: [
      {
        label: "Cadastrar Produto",
        href: "#products-register",
        page: "cadastrar-produto",
      },
      {
        label: "Listar Produtos",
        href: "#products-list",
        page: "listar-produtos",
      },
    ],
  },
  {
    label: "Funcionários",
    href: "#employees",
    icon: (
      <svg viewBox="0 0 24 24" aria-hidden="true">
        <rect x="4" y="3.5" width="16" height="17" rx="2.5" />
        <circle cx="12" cy="10" r="3" />
        <path d="M7.5 17.5a4.5 4.5 0 0 1 9 0" />
      </svg>
    ),
    active: false,
    children: [
      {
        label: "Cadastrar Funcionário",
        href: "#employees-register",
        page: "cadastrar-funcionario",
      },
      {
        label: "Listar Funcionários",
        href: "#employees-list",
        page: "listar-funcionarios",
      },
    ],
  },
];

/**
 * Filtra a navegação mantendo somente as telas que a sessão pode abrir.
 * Grupos sem nenhum subitem permitido são removidos.
 */
function filtrarNavegacao(
  itens: NavigationItem[],
  podeAcessar: (pagina: AppPage) => boolean,
): NavigationItem[] {
  return itens.flatMap((item) => {
    if (item.children) {
      const filhos = item.children.filter((child) => podeAcessar(child.page));

      return filhos.length > 0 ? [{ ...item, children: filhos }] : [];
    }

    return item.page === undefined || podeAcessar(item.page) ? [item] : [];
  });
}

/**
 * Retorna as iniciais (até duas letras) exibidas no rodapé.
 */
function obterIniciais(nome: string): string {
  const partes = nome.trim().split(/\s+/).filter(Boolean);

  if (partes.length === 0) {
    return "FD";
  }

  const primeira = partes[0][0];
  const ultima = partes.length > 1 ? partes[partes.length - 1][0] : "";

  return `${primeira}${ultima}`.toLocaleUpperCase("pt-BR");
}

/**
 * Renderiza a navegação e controla a expansão dos grupos.
 * Os grupos começam recolhidos; clicar no título mostra ou esconde os subitens.
 * Exibe somente as telas permitidas e, no rodapé, a pessoa autenticada,
 * a troca de senha e a saída do sistema.
 */
export function Sidebar({ paginaAtiva, onNavigate, podeAcessar }: SidebarProps) {
  const { sessao, sair } = useAutenticacao();
  const [gruposAbertos, setGruposAbertos] = useState<Record<string, boolean>>(
    {},
  );
  const itensPermitidos = filtrarNavegacao(navigationItems, podeAcessar);

  /**
   * Confirma e encerra a sessão.
   */
  async function solicitarSaida() {
    const confirmou = await confirmarAcao(
      "Sair do sistema?",
      "A sessão será encerrada neste navegador.",
    );

    if (!confirmou) {
      return;
    }

    try {
      await sair();
    } catch {
      void notificar("warning", "Sessão encerrada neste navegador.");
    }
  }

  return (
    <aside className="sidebar" aria-label="Navegação principal">
      <a className="sidebar-brand" href="#" aria-label="Forno Digital, início">
        <img
          className="sidebar-brand-logo"
          src="/branding/forno-digital-icon.png"
          alt=""
          aria-hidden="true"
        />
        <span className="sidebar-brand-name">Forno Digital</span>
      </a>

      <nav className="sidebar-nav" aria-label="Seções do sistema">
        {itensPermitidos.map((item) => {
          const paginaFilhaAtiva =
            item.children?.some((child) => child.page === paginaAtiva) ?? false;

          const ativo =
            (item.page !== undefined && item.page === paginaAtiva) ||
            paginaFilhaAtiva;

          const grupoAberto = gruposAbertos[item.label] ?? false;

          return (
            <div className="sidebar-nav-group" key={item.label}>
              {item.children ? (
                <button
                  className={`sidebar-link sidebar-group-toggle${ativo ? " sidebar-link-active" : ""}`}
                  type="button"
                  aria-expanded={grupoAberto}
                  onClick={() => {
                    setGruposAbertos((atuais) => ({
                      ...atuais,
                      [item.label]: !grupoAberto,
                    }));
                  }}
                >
                  <span className="sidebar-link-icon">{item.icon}</span>
                  <span className="sidebar-link-label">{item.label}</span>
                  <span
                    className={`sidebar-group-chevron${grupoAberto ? " sidebar-group-chevron-open" : ""}`}
                    aria-hidden="true"
                  >
                    ›
                  </span>
                </button>
              ) : (
                <a
                  className={`sidebar-link${ativo ? " sidebar-link-active" : ""}`}
                  href={item.href}
                  aria-current={item.page === paginaAtiva ? "page" : undefined}
                  onClick={
                    item.page
                      ? (event) => {
                        event.preventDefault();
                        onNavigate(item.page!);
                      }
                      : undefined
                  }
                >
                  <span className="sidebar-link-icon">{item.icon}</span>
                  <span className="sidebar-link-label">{item.label}</span>
                </a>
              )}

              {item.children && grupoAberto && (
                <div
                  className="sidebar-subnav"
                  aria-label={`Seções de ${item.label.toLocaleLowerCase("pt-BR")}`}
                >
                  {item.children.map((child) => {
                    const filhoAtivo = child.page === paginaAtiva;

                    return (
                      <a
                        className={`sidebar-subnav-link${filhoAtivo ? " sidebar-subnav-link-active" : ""}`}
                        href={child.href}
                        key={child.page}
                        aria-current={filhoAtivo ? "page" : undefined}
                        onClick={(event) => {
                          event.preventDefault();

                          setGruposAbertos((atuais) => ({
                            ...atuais,
                            [item.label]: true,
                          }));

                          onNavigate(child.page);
                        }}
                      >
                        <span className="sidebar-subnav-label">
                          {child.label}
                        </span>
                      </a>
                    );
                  })}
                </div>
              )}
            </div>
          );
        })}
      </nav>

      <nav className="sidebar-session" aria-label="Sessão">
        <a
          className={`sidebar-link${paginaAtiva === "alterar-senha" ? " sidebar-link-active" : ""}`}
          href="#change-password"
          aria-current={paginaAtiva === "alterar-senha" ? "page" : undefined}
          onClick={(event) => {
            event.preventDefault();
            onNavigate("alterar-senha");
          }}
        >
          <span className="sidebar-link-icon">
            <svg viewBox="0 0 24 24" aria-hidden="true">
              <rect x="5" y="10.5" width="14" height="10" rx="2" />
              <path d="M8 10.5V8a4 4 0 0 1 8 0v2.5M12 14.5v2" />
            </svg>
          </span>
          <span className="sidebar-link-label">Alterar senha</span>
        </a>

        <button
          className="sidebar-link sidebar-group-toggle"
          type="button"
          onClick={() => void solicitarSaida()}
        >
          <span className="sidebar-link-icon">
            <svg viewBox="0 0 24 24" aria-hidden="true">
              <path d="M14 4h4a2 2 0 0 1 2 2v12a2 2 0 0 1-2 2h-4" />
              <path d="M10 16l-4-4 4-4M6 12h10" />
            </svg>
          </span>
          <span className="sidebar-link-label">Sair</span>
        </button>
      </nav>

      <div className="sidebar-footer">
        <span className="sidebar-footer-mark" aria-hidden="true">
          {obterIniciais(sessao?.nome ?? "")}
        </span>
        <span className="sidebar-footer-label sidebar-user">
          <span className="sidebar-user-name">{sessao?.nome ?? "Forno Digital"}</span>
          <span className="sidebar-user-role">
            {sessao?.funcoes.join(", ") || "Painel da padaria"}
          </span>
        </span>
      </div>
    </aside>
  );
}