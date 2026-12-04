import type { Produto } from "../../produtos/types/produto";
import { formatUnidadeMedida } from "../../../shared/utils/unidadeMedida";

/**
 * Função utilitária para determinar e descrever o status de estoque atual de um produto 
 * com base em sua disponibilidade, controle de estoque e quantidade remanescente.
 * 
 * Usada pela lista de produtos e pelos favoritos da Visão Geral.
 */
export function getStockStatus(produto: Produto): string {
  if (!produto.disponivel) {
    return "Indisponível";
  }

  if (!produto.controlaEstoque) {
    return "Disponível · estoque não controlado";
  }

  if (produto.quantidadeEstoque === null) {
    return "Quantidade em estoque não informada";
  }

  if (produto.quantidadeEstoque > 0) {
    const quantidade = produto.quantidadeEstoque.toLocaleString("pt-BR");
    const unidade = formatUnidadeMedida(produto.unidadeMedida);

    return `${quantidade} ${unidade} · Em estoque`;
  }

  return "Sem estoque";
}

/**
 * Função utilitária para determinar a classe CSS correspondente ao status de estoque do produto, 
 * permitindo aplicar estilizações visuais diferenciadas (indisponível, sem estoque ou disponível).
 * 
 * Usada pela lista de produtos e pelos favoritos da Visão Geral.
 */
export function getStockStatusClass(produto: Produto): string {
  if (!produto.disponivel) {
    return "status-unavailable";
  }

  if (produto.controlaEstoque && produto.quantidadeEstoque === 0) {
    return "status-out-of-stock";
  }

  return "status-available";
}
