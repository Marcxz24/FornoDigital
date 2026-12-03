import type { ReactNode } from "react";

interface CabecalhoPaginaProps {
  secao: string;
  titulo: string;
  descricao: string;
  /** Ações exibidas à direita (por exemplo, o botão de cadastro). */
  acoes?: ReactNode;
}

/**
 * Cabeçalho padrão das telas de gestão (marca, seção, título e descrição).
 */
export function CabecalhoPagina({ secao, titulo, descricao, acoes }: CabecalhoPaginaProps) {
  return (
    <header className="page-header clients-page-header">
      <div className="brand-mark" aria-hidden="true">
        <img className="brand-mark-image" src="/branding/forno-digital-icon.png" alt="" />
      </div>

      <div className="dashboard-heading">
        <p className="client-eyebrow">{secao}</p>
        <h1>{titulo}</h1>
        <p className="page-subtitle">{descricao}</p>
      </div>

      {acoes}
    </header>
  );
}
