import { useEffect, useState } from "react";
import type { Produto } from "../../produtos/types/produto";
import { useAutenticacao } from "../../autenticacao/hooks/useAutenticacao";
import {
  alterarFavoritoProduto,
  listarProdutosFavoritos,
} from "../../../infrastructure/api/produtosApi";
import { EmptyState } from "../../../shared/components/EmptyState";
import { ErrorState } from "../../../shared/components/ErrorState";
import { LoadingState } from "../../../shared/components/LoadingState";
import { formatCurrency } from "../../../shared/utils/formatCurrency";
import { notificar } from "../../../shared/utils/notificacoes";
import { getStockStatus, getStockStatusClass } from "../utils/estoqueProduto";

interface EstadoFavoritos {
  dados: Produto[] | null;
  erro: string | null;
}

/**
 * Painel da Visão Geral com os produtos marcados como favoritos.
 * Os produtos são marcados na tela de produtos; aqui é possível desmarcá-los.
 */
export function FavoriteProducts() {
  const { possuiPermissao } = useAutenticacao();
  const podeAlterar = possuiPermissao("EditarProdutos");
  const [estado, setEstado] = useState<EstadoFavoritos>({ dados: null, erro: null });
  const [versao, setVersao] = useState(0);
  const [removendoId, setRemovendoId] = useState<string | null>(null);

  useEffect(() => {
    let ativo = true;

    listarProdutosFavoritos().then(
      (dados) => {
        if (ativo) {
          setEstado({ dados, erro: null });
        }
      },
      (error: unknown) => {
        if (ativo) {
          setEstado({
            dados: null,
            erro: error instanceof Error ? error.message : "Não foi possível carregar os favoritos.",
          });
        }
      },
    );

    return () => {
      ativo = false;
    };
  }, [versao]);

  async function removerFavorito(produto: Produto) {
    setRemovendoId(produto.id);

    try {
      await alterarFavoritoProduto(produto.id, { favorito: false });
      void notificar("success", `${produto.nome} removido dos favoritos.`);
      setVersao((atual) => atual + 1);
    } catch (error: unknown) {
      void notificar(
        "error",
        error instanceof Error ? error.message : "Não foi possível remover o favorito.",
      );
    } finally {
      setRemovendoId(null);
    }
  }

  const favoritos = estado.dados;

  return (
    <section className="panel favorite-products" aria-labelledby="dashboard-favoritos-titulo">
      <div className="panel-heading">
        <div>
          <p className="eyebrow">Destaques</p>
          <h2 id="dashboard-favoritos-titulo">Produtos favoritos</h2>
        </div>
        {favoritos && favoritos.length > 0 && (
          <span className="section-count">
            {favoritos.length} {favoritos.length === 1 ? "produto" : "produtos"}
          </span>
        )}
      </div>

      {estado.erro ? (
        <ErrorState message={estado.erro} />
      ) : favoritos === null ? (
        <LoadingState message="Carregando favoritos..." />
      ) : favoritos.length === 0 ? (
        <EmptyState message="Nenhum produto favorito. Marque produtos com a estrela na tela de produtos." />
      ) : (
        <ul className="favorite-products-list">
          {favoritos.map((produto) => (
            <li className="favorite-products-item" key={produto.id}>
              <div className="favorite-products-info">
                <span className="favorite-products-name">{produto.nome}</span>
                <span className={`stock-status ${getStockStatusClass(produto)}`}>
                  {getStockStatus(produto)}
                </span>
              </div>
              <span className="favorite-products-price">{formatCurrency(produto.preco)}</span>
              {podeAlterar && (
                <button
                  className="product-favorite-toggle product-favorite-active"
                  type="button"
                  onClick={() => void removerFavorito(produto)}
                  disabled={removendoId === produto.id}
                  aria-label={`Remover ${produto.nome} dos favoritos`}
                  title="Remover dos favoritos"
                >
                  <svg viewBox="0 0 24 24" aria-hidden="true">
                    <path d="m12 3.5 2.6 5.3 5.9.9-4.3 4.1 1 5.8-5.2-2.7-5.2 2.7 1-5.8-4.3-4.1 5.9-.9L12 3.5Z" />
                  </svg>
                </button>
              )}
            </li>
          ))}
        </ul>
      )}
    </section>
  );
}
