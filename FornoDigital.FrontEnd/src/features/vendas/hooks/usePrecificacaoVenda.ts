import { useEffect, useState } from "react";
import { calcularVenda } from "../../../infrastructure/api/vendasApi";
import { useValorAtrasado } from "../../../shared/hooks/useValorAtrasado";
import type { CalcularVendaRequest, PrecificacaoVenda } from "../types/venda";

/** Pausa, em milissegundos, antes de recalcular a venda após uma alteração. */
const ATRASO_CALCULO_MS = 350;

interface RespostaCalculo {
  chave: string | null;
  dados: PrecificacaoVenda | null;
  erro: string | null;
}

/**
 * Pede à API os valores da venda (ofertas, cupom, desconto manual, pontos e total)
 * sempre que o carrinho ou os descontos mudam. O frontend não calcula preços:
 * exibe exatamente o que a API devolve, a mesma regra usada no registro.
 *
 * @param request Dados atuais da venda, ou null quando ainda não há itens válidos.
 */
export function usePrecificacaoVenda(request: CalcularVendaRequest | null) {
  const chaveAtual = request ? JSON.stringify(request) : null;
  const chaveAplicada = useValorAtrasado(chaveAtual, ATRASO_CALCULO_MS);
  const [resposta, setResposta] = useState<RespostaCalculo>({
    chave: null,
    dados: null,
    erro: null,
  });

  useEffect(() => {
    if (chaveAplicada === null) {
      return;
    }

    let ativa = true;

    calcularVenda(JSON.parse(chaveAplicada) as CalcularVendaRequest).then(
      (dados) => {
        if (ativa) {
          setResposta({ chave: chaveAplicada, dados, erro: null });
        }
      },
      (error: unknown) => {
        if (ativa) {
          setResposta({
            chave: chaveAplicada,
            dados: null,
            erro: error instanceof Error ? error.message : "Não foi possível calcular a venda.",
          });
        }
      },
    );

    return () => {
      ativa = false;
    };
  }, [chaveAplicada]);

  if (chaveAtual === null) {
    return { dados: null, erro: null, calculando: false, atualizado: false };
  }

  const atualizado = resposta.chave === chaveAtual;

  return {
    // Mantém o último cálculo visível enquanto o novo é feito.
    dados: resposta.dados,
    erro: atualizado ? resposta.erro : null,
    calculando: !atualizado,
    atualizado,
  };
}
