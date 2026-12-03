import { EmptyState } from "../../../shared/components/EmptyState";
import { formatCurrency } from "../../../shared/utils/formatCurrency";
import type { Produto } from "../../produtos/types/produto";
import type { PrecificacaoVenda } from "../types/venda";

export interface ItemCarrinho {
  produto: Produto;
  quantidade: string;
}

interface SaleCartProps {
  itens: ItemCarrinho[];
  /** Valores calculados pela API; null enquanto não houver cálculo. */
  precificacao: PrecificacaoVenda | null;
  onAlterarQuantidade: (produtoId: string, quantidade: string) => void;
  onRemoverProduto: (produtoId: string) => void;
}

/**
 * Carrinho do caixa. Os subtotais exibidos vêm do cálculo da API.
 */
export function SaleCart({
  itens,
  precificacao,
  onAlterarQuantidade,
  onRemoverProduto,
}: SaleCartProps) {
  function handleQuantityChange(produto: Produto, quantidade: string) {
    const quantidadeNumerica = Number(quantidade);
    const estoque = produto.quantidadeEstoque;

    if (
      quantidade !== "" &&
      produto.controlaEstoque &&
      estoque !== null &&
      Number.isFinite(quantidadeNumerica) &&
      quantidadeNumerica > estoque
    ) {
      onAlterarQuantidade(produto.id, String(estoque));
      return;
    }

    onAlterarQuantidade(produto.id, quantidade);
  }

  return (
    <section className="sale-cart" aria-labelledby="sale-cart-title">
      <div className="sale-cart-heading">
        <div>
          <p className="eyebrow">Itens selecionados</p>
          <h2 id="sale-cart-title">Carrinho</h2>
        </div>
        <span className="section-count">
          {itens.length} {itens.length === 1 ? "produto" : "produtos"}
        </span>
      </div>

      {itens.length === 0 ? (
        <EmptyState message="Busque um produto pelo nome para começar a venda." />
      ) : (
        <div className="sale-cart-table-wrapper">
          <table className="sale-cart-table">
            <thead>
              <tr>
                <th scope="col">Produto</th>
                <th scope="col">Preço unitário</th>
                <th scope="col">Quantidade</th>
                <th scope="col">Subtotal</th>
                <th scope="col">
                  <span className="visually-hidden">Ações</span>
                </th>
              </tr>
            </thead>

            <tbody>
              {itens.map(({ produto, quantidade }) => {
                // Linhas calculadas pela API para o produto (preço normal e/ou oferta).
                const linhas =
                  precificacao?.itens.filter((linha) => linha.produtoId === produto.id) ?? [];
                const subtotal =
                  linhas.length > 0
                    ? linhas.reduce((total, linha) => total + linha.subtotal, 0)
                    : null;
                const linhaOferta = linhas.find((linha) => linha.ofertaId !== null);

                return (
                  <tr key={produto.id}>
                    <th scope="row">
                      <span className="sale-cart-product-name">
                        {produto.nome}
                      </span>
                      {linhaOferta && (
                        <span className="pos-offer-badge" title={linhaOferta.tituloOferta ?? undefined}>
                          Oferta: {formatCurrency(linhaOferta.precoUnitario)} em{" "}
                          {linhaOferta.quantidade.toLocaleString("pt-BR")} un.
                        </span>
                      )}
                      <span className="sale-cart-product-stock">
                        {produto.controlaEstoque
                          ? `Estoque: ${produto.quantidadeEstoque ?? 0}`
                          : "Estoque não controlado"}
                      </span>
                    </th>

                    <td>{formatCurrency(produto.preco)}</td>

                    <td>
                      <input
                        className="sale-cart-quantity"
                        type="number"
                        min="0.01"
                        step="any"
                        max={
                          produto.controlaEstoque
                            ? produto.quantidadeEstoque ?? undefined
                            : undefined
                        }
                        value={quantidade}
                        onChange={(event) =>
                          handleQuantityChange(produto, event.target.value)
                        }
                        aria-label={`Quantidade de ${produto.nome}`}
                      />
                    </td>

                    <td>{subtotal === null ? "—" : formatCurrency(subtotal)}</td>

                    <td>
                      <button
                        className="sale-cart-remove"
                        type="button"
                        onClick={() => onRemoverProduto(produto.id)}
                        aria-label={`Remover ${produto.nome} do carrinho`}
                      >
                        Remover
                      </button>
                    </td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        </div>
      )}
    </section>
  );
}