import type { Produto } from "../../produtos/types/produto";
import { EmptyState } from "../../../shared/components/EmptyState";
import { ErrorState } from "../../../shared/components/ErrorState";
import { LoadingState } from "../../../shared/components/LoadingState";
import { formatCurrency } from "../../../shared/utils/formatCurrency";
import { formatUnidadeMedida } from "../../../shared/utils/unidadeMedida";
import { getStockStatus, getStockStatusClass } from "../utils/estoqueProduto";

/**
 * Define as propriedades (props) aceitas pelo componente <see cref="ProductList"/>.
 */
interface ProductListProps {
  /** A lista de produtos a ser renderizada. */
  produtos: Produto[];
  /** Indica se os dados dos produtos ainda estão carregando. */
  loading: boolean;
  /** Mensagem de erro caso ocorra uma falha ao carregar os produtos. */
  error: string | null;
}

/**
 * Componente de listagem de produtos (<see cref="ProductList"/>) responsável por gerenciar a exibição 
 * dos estados de carregamento, erro, vazio ou a listagem detalhada dos registros de produtos cadastrados na vitrine.
 */
export function ProductList({ produtos, loading, error }: ProductListProps) {
  return (
    <section className="panel" aria-labelledby="products-title">
      <div className="panel-heading">
        <div>
          <p className="eyebrow">Vitrine</p>
          <h2 id="products-title">Produtos</h2>
        </div>
        {!loading && !error && (
          <span className="section-count">
            {produtos.length} {produtos.length === 1 ? "produto" : "produtos"}
          </span>
        )}
      </div>

      {loading ? (
        <LoadingState message="Carregando produtos..." />
      ) : error ? (
        <ErrorState message={error} />
      ) : produtos.length === 0 ? (
        <EmptyState message="Nenhum produto cadastrado." />
      ) : (
        <ul className="record-list">
          {produtos.map((produto) => (
            <li className="record-card product-card" key={produto.id}>
              <div className="product-card-heading">
                <div className="product-mark" aria-hidden="true">
                  ✳
                </div>
                <div className="record-title">
                  <h3>{produto.nome}</h3>
                  <p>
                    {produto.descricao?.trim() || "Sem descrição informada"}
                  </p>
                </div>
              </div>

              <div className="product-card-footer">
                <div>
                  <p className="product-price">{formatCurrency(produto.preco)}</p>
                  <p className="product-unit">
                    por {formatUnidadeMedida(produto.unidadeMedida)}
                  </p>
                </div>
                <span className={`stock-status ${getStockStatusClass(produto)}`}>
                  {getStockStatus(produto)}
                </span>
              </div>
            </li>
          ))}
        </ul>
      )}
    </section>
  );
}