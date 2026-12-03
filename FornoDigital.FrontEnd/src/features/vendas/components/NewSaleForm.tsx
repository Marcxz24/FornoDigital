import { useEffect, useMemo, useRef, useState, type FormEvent } from "react";
import type { Cliente } from "../../clientes/types/cliente";
import type { Produto } from "../../produtos/types/produto";
import type { Oferta } from "../../ofertas/types/oferta";
import type { Entregador } from "../../entregas/types/entrega";
import { useAutenticacao } from "../../autenticacao/hooks/useAutenticacao";
import { listarOfertasVigentes } from "../../../infrastructure/api/ofertasApi";
import { listarEntregadores } from "../../../infrastructure/api/entregasApi";
import { EmptyState } from "../../../shared/components/EmptyState";
import { ErrorState } from "../../../shared/components/ErrorState";
import { LoadingState } from "../../../shared/components/LoadingState";
import { notificar } from "../../../shared/utils/notificacoes";
import { usePrecificacaoVenda } from "../hooks/usePrecificacaoVenda";
import { ProductSearch } from "./ProductSearch";
import { SaleCart, type ItemCarrinho } from "./SaleCart";
import { SaleDelivery } from "./SaleDelivery";
import {
  CAMPOS_OBRIGATORIOS_ENTREGA,
  ENTREGA_VAZIA,
  type DadosEntregaFormulario,
} from "../utils/entregaFormulario";
import { SaleSummary } from "./SaleSummary";
import type {
  CalcularVendaRequest,
  DadosEntregaRequest,
  FormaPagamentoCodigo,
  RegistrarVendaRequest,
  Venda,
} from "../types/venda";

interface NewSaleFormProps {
  clientes: Cliente[];
  clientesLoading: boolean;
  clientesError: string | null;
  produtos: Produto[];
  produtosLoading: boolean;
  produtosError: string | null;
  registrando: boolean;
  onRegistrar: (request: RegistrarVendaRequest) => Promise<Venda>;
  onSuccess: (venda: Venda) => void;
  onCancel: () => void;
}

/**
 * Gera a chave que identifica uma tentativa de venda. Se o envio for repetido
 * (por exemplo, após falha de rede), a API devolve a mesma venda em vez de duplicá-la.
 */
function novaChaveIdempotencia(): string {
  return crypto.randomUUID();
}

/**
 * Converte um texto em número inteiro não negativo; vazio vale zero.
 */
function lerInteiro(texto: string): number {
  const valor = Number(texto);

  return Number.isInteger(valor) && valor > 0 ? valor : 0;
}

function textoOuNulo(texto: string): string | null {
  const valor = texto.trim();

  return valor === "" ? null : valor;
}

/**
 * Apresenta o caixa: produtos, carrinho, entrega e resumo.
 * Os valores (ofertas, cupom, pontos e total) são calculados pela API
 * a cada alteração; o frontend apenas exibe o resultado.
 */
export function NewSaleForm({
  clientes,
  clientesLoading,
  clientesError,
  produtos,
  produtosLoading,
  produtosError,
  registrando,
  onRegistrar,
  onSuccess,
  onCancel,
}: NewSaleFormProps) {
  const { possuiPermissao } = useAutenticacao();
  const podeVerOfertas = possuiPermissao("ConsultarOfertas");
  const podeVerEntregadores = possuiPermissao("ConsultarEntregas");

  const [clienteId, setClienteId] = useState("");
  const [itensCarrinho, setItensCarrinho] = useState<ItemCarrinho[]>([]);
  const [desconto, setDesconto] = useState("0");
  const [codigoCupom, setCodigoCupom] = useState("");
  const [pontos, setPontos] = useState("");
  const [formaPagamento, setFormaPagamento] = useState<FormaPagamentoCodigo | "">("");
  const [entregaAtiva, setEntregaAtiva] = useState(false);
  const [entrega, setEntrega] = useState<DadosEntregaFormulario>(ENTREGA_VAZIA);
  const [ofertas, setOfertas] = useState<Oferta[]>([]);
  const [entregadores, setEntregadores] = useState<Entregador[]>([]);
  const submissaoEmAndamento = useRef(false);
  const chaveIdempotencia = useRef(novaChaveIdempotencia());

  // Ofertas ativas (somente para destacar o preço na busca) e entregadores ativos.
  useEffect(() => {
    let ativo = true;

    if (podeVerOfertas) {
      listarOfertasVigentes().then(
        (lista) => ativo && setOfertas(lista),
        () => undefined,
      );
    }

    if (podeVerEntregadores) {
      listarEntregadores(true).then(
        (lista) => ativo && setEntregadores(lista),
        () => undefined,
      );
    }

    return () => {
      ativo = false;
    };
  }, [podeVerOfertas, podeVerEntregadores]);

  const ofertasPorProduto = useMemo(
    () => new Map(ofertas.map((oferta) => [oferta.produtoId, oferta])),
    [ofertas],
  );

  const produtosDisponiveis = produtos.filter(
    (produto) =>
      produto.disponivel &&
      (!produto.controlaEstoque || (produto.quantidadeEstoque ?? 0) > 0),
  );

  const quantidadeTotal = itensCarrinho.reduce((total, item) => {
    const quantidade = Number(item.quantidade);

    return Number.isFinite(quantidade) && quantidade > 0
      ? total + quantidade
      : total;
  }, 0);

  const descontoNumerico = Number(desconto);
  const descontoValido =
    desconto.trim() === "" || (Number.isFinite(descontoNumerico) && descontoNumerico >= 0);
  const pontosNumerico = lerInteiro(pontos);

  // Pedido de cálculo: só é enviado quando todos os itens têm quantidade válida.
  const itensValidos = itensCarrinho.every((item) => {
    const quantidade = Number(item.quantidade);
    return Number.isFinite(quantidade) && quantidade > 0;
  });

  const pedidoCalculo: CalcularVendaRequest | null =
    itensCarrinho.length > 0 && itensValidos && descontoValido
      ? {
          clienteId: clienteId || null,
          itens: itensCarrinho.map((item) => ({
            produtoId: item.produto.id,
            quantidade: Number(item.quantidade),
          })),
          codigoCupom: textoOuNulo(codigoCupom),
          desconto: desconto.trim() === "" ? 0 : descontoNumerico,
          pontosResgatar: clienteId ? pontosNumerico : 0,
        }
      : null;

  const calculo = usePrecificacaoVenda(pedidoCalculo);
  const precificacao = pedidoCalculo ? calculo.dados : null;

  /**
   * Troca o cliente. Os pontos digitados pertencem ao cliente anterior e são limpos.
   */
  function alterarCliente(novoClienteId: string) {
    setClienteId(novoClienteId);
    setPontos("");
  }

  /**
   * Preenche a entrega com o endereço e o telefone do cadastro do cliente.
   */
  function usarEnderecoCliente() {
    const cliente = clientes.find((item) => item.id === clienteId);

    if (!cliente) {
      return;
    }

    setEntrega((atual) => ({
      ...atual,
      rua: cliente.endereco ?? atual.rua,
      numero: cliente.numeroCasa ?? atual.numero,
      bairro: cliente.bairro ?? atual.bairro,
      cidade: cliente.cidade ?? atual.cidade,
      telefoneContato: cliente.telefone ?? atual.telefoneContato,
    }));
  }

  /**
   * Adiciona um produto ao carrinho ou incrementa sua quantidade.
   * Quando há controle de estoque, não permite ultrapassar a quantidade disponível.
   */
  function adicionarProduto(produto: Produto) {
    const itemExistente = itensCarrinho.find(
      (item) => item.produto.id === produto.id,
    );

    if (!itemExistente) {
      setItensCarrinho((atuais) => [...atuais, { produto, quantidade: "1" }]);
      return;
    }

    const quantidadeAtual = Number(itemExistente.quantidade);
    const quantidadeNova =
      (Number.isFinite(quantidadeAtual) ? quantidadeAtual : 0) + 1;
    const estoqueMaximo = produto.controlaEstoque
      ? produto.quantidadeEstoque ?? 0
      : null;

    if (estoqueMaximo !== null && quantidadeNova > estoqueMaximo) {
      void notificar(
        "warning",
        `Não há estoque suficiente para adicionar mais "${produto.nome}".`,
      );
      return;
    }

    setItensCarrinho((atuais) =>
      atuais.map((item) =>
        item.produto.id === produto.id
          ? { ...item, quantidade: String(quantidadeNova) }
          : item,
      ),
    );
  }

  function alterarQuantidade(produtoId: string, quantidade: string) {
    setItensCarrinho((atuais) =>
      atuais.map((item) =>
        item.produto.id === produtoId ? { ...item, quantidade } : item,
      ),
    );
  }

  function removerProduto(produtoId: string) {
    setItensCarrinho((atuais) =>
      atuais.filter((item) => item.produto.id !== produtoId),
    );
  }

  /**
   * Monta os dados da entrega ou devolve a mensagem do primeiro campo obrigatório vazio.
   */
  function montarEntrega(): DadosEntregaRequest | string {
    const faltando = CAMPOS_OBRIGATORIOS_ENTREGA.find(({ campo }) => entrega[campo].trim() === "");

    if (faltando) {
      return `Informe ${faltando.rotulo} da entrega.`;
    }

    return {
      cep: textoOuNulo(entrega.cep),
      rua: entrega.rua.trim(),
      numero: entrega.numero.trim(),
      complemento: textoOuNulo(entrega.complemento),
      bairro: entrega.bairro.trim(),
      cidade: entrega.cidade.trim(),
      referencia: textoOuNulo(entrega.referencia),
      telefoneContato: entrega.telefoneContato.trim(),
      observacoes: textoOuNulo(entrega.observacoes),
      entregadorId: entrega.entregadorId || null,
    };
  }

  /**
   * Valida o preenchimento e envia a venda. A API recalcula todos os valores;
   * a trava e a chave de idempotência impedem vendas duplicadas.
   */
  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();

    if (registrando || submissaoEmAndamento.current) {
      return;
    }

    if (produtosLoading || produtosError !== null) {
      void notificar("warning", "Aguarde o carregamento dos produtos antes de registrar.");
      return;
    }

    if (itensCarrinho.length === 0) {
      void notificar("warning", "Adicione pelo menos um produto à venda.");
      return;
    }

    if (!itensValidos) {
      void notificar("warning", "Informe quantidades maiores que zero para todos os produtos.");
      return;
    }

    if (!descontoValido) {
      void notificar("warning", "Informe um desconto igual ou maior que zero.");
      return;
    }

    if (formaPagamento === "") {
      void notificar("warning", "Selecione a forma de pagamento.");
      return;
    }

    if (!calculo.atualizado || calculo.erro !== null) {
      void notificar(
        "warning",
        calculo.erro ?? "Aguarde o cálculo dos valores antes de registrar.",
      );
      return;
    }

    if (precificacao?.mensagemCupom && codigoCupom.trim()) {
      void notificar("warning", `Cupom não aplicado: ${precificacao.mensagemCupom} Remova o código para continuar.`);
      return;
    }

    if (precificacao?.mensagemPontos && pontosNumerico > 0) {
      void notificar("warning", precificacao.mensagemPontos);
      return;
    }

    let dadosEntrega: DadosEntregaRequest | null = null;

    if (entregaAtiva) {
      const resultado = montarEntrega();

      if (typeof resultado === "string") {
        void notificar("warning", resultado);
        return;
      }

      dadosEntrega = resultado;
    }

    const request: RegistrarVendaRequest = {
      clienteId: clienteId || null,
      itens: pedidoCalculo!.itens,
      desconto: pedidoCalculo!.desconto,
      formaPagamento,
      codigoCupom: pedidoCalculo!.codigoCupom,
      pontosResgatar: pedidoCalculo!.pontosResgatar,
      entrega: dadosEntrega,
      chaveIdempotencia: chaveIdempotencia.current,
    };

    submissaoEmAndamento.current = true;

    try {
      const vendaRegistrada = await onRegistrar(request);

      setClienteId("");
      setItensCarrinho([]);
      setDesconto("0");
      setCodigoCupom("");
      setPontos("");
      setFormaPagamento("");
      setEntregaAtiva(false);
      setEntrega(ENTREGA_VAZIA);
      // A próxima venda é uma nova tentativa.
      chaveIdempotencia.current = novaChaveIdempotencia();

      onSuccess(vendaRegistrada);
    } catch {
      // A página apresenta a falha usando uma notificação SweetAlert2.
      // A venda permanece preenchida (com a mesma chave) para uma nova tentativa.
    } finally {
      submissaoEmAndamento.current = false;
    }
  }

  return (
    <form className="pos-layout" onSubmit={handleSubmit} noValidate>
      <div className="pos-main-column">
        <div className="panel pos-product-panel">
          {produtosLoading ? (
            <LoadingState message="Carregando produtos..." />
          ) : produtosError ? (
            <ErrorState
              message={`Não foi possível carregar produtos: ${produtosError}`}
            />
          ) : produtosDisponiveis.length === 0 ? (
            <EmptyState message="Não há produtos disponíveis para venda." />
          ) : (
            <ProductSearch
              produtos={produtosDisponiveis}
              onSelectProduto={adicionarProduto}
              ofertasPorProduto={ofertasPorProduto}
            />
          )}
        </div>

        <div className="panel pos-cart-panel">
          <SaleCart
            itens={itensCarrinho}
            precificacao={precificacao}
            onAlterarQuantidade={alterarQuantidade}
            onRemoverProduto={removerProduto}
          />
        </div>

        <div className="panel pos-delivery-panel">
          <SaleDelivery
            ativa={entregaAtiva}
            onAtivaChange={setEntregaAtiva}
            dados={entrega}
            onChange={setEntrega}
            entregadores={entregadores}
            onUsarEnderecoCliente={clienteId ? usarEnderecoCliente : undefined}
            desabilitado={registrando}
          />
        </div>
      </div>

      <SaleSummary
        clientes={clientes}
        clientesLoading={clientesLoading}
        clientesError={clientesError}
        clienteId={clienteId}
        onClienteChange={alterarCliente}
        desconto={desconto}
        onDescontoChange={setDesconto}
        codigoCupom={codigoCupom}
        onCodigoCupomChange={setCodigoCupom}
        pontos={pontos}
        onPontosChange={setPontos}
        quantidadeItens={quantidadeTotal}
        precificacao={precificacao}
        calculando={pedidoCalculo !== null && calculo.calculando}
        erroCalculo={calculo.erro}
        registrando={registrando}
        submitDesabilitado={
          itensCarrinho.length === 0 ||
          produtosLoading ||
          produtosError !== null ||
          produtosDisponiveis.length === 0
        }
        onCancel={onCancel}
        formaPagamento={formaPagamento}
        onFormaPagamentoChange={setFormaPagamento}
      />
    </form>
  );
}