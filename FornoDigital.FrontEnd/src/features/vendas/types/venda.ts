/**
 * Representa um item retornado dentro de uma venda.
 */
export interface ItemVenda {
  id: string;
  produtoId: string;
  nomeProduto: string;
  quantidade: number;
  /** Preço praticado (promocional quando houve oferta). */
  precoUnitario: number;
  subtotal: number;
  /** Oferta aplicada ao item, quando houver. */
  ofertaId: string | null;
  /** Preço de tabela no momento da venda; preenchido somente quando houve oferta. */
  precoOriginal: number | null;
  /** Economia do item com a oferta. */
  descontoOferta: number;
}

/**
 * Representa uma venda retornada pela API, com a origem de cada desconto.
 */
export interface Venda {
  id: string;
  clienteId: string | null;
  itens: ItemVenda[];
  /** Soma dos itens pelo preço praticado (já com as ofertas). */
  subtotal: number;
  /** Desconto total: cupom + manual + pontos. */
  desconto: number;
  total: number;
  formaPagamento: number;
  dataCriacao: string;
  descontoOfertas: number;
  descontoCupom: number;
  codigoCupom: string | null;
  descontoManual: number;
  descontoPontos: number;
  pontosResgatados: number;
  pontosGanhos: number;
}

/**
 * Representa um item enviado no pedido de registro.
 * O preço é obtido e calculado pelo Back-End.
 */
export interface ItemVendaRequest {
  produtoId: string;
  quantidade: number;
}

/**
 * Endereço e contato da entrega. É copiado para a entrega e não altera o cadastro do cliente.
 */
export interface DadosEntregaRequest {
  cep: string | null;
  rua: string;
  numero: string;
  complemento: string | null;
  bairro: string;
  cidade: string;
  referencia: string | null;
  telefoneContato: string;
  observacoes: string | null;
  entregadorId: string | null;
}

/**
 * Representa o corpo enviado para registrar uma venda.
 * Somente o que o caixa escolhe é enviado; preços, ofertas, cupom e pontos
 * são recalculados pela API.
 */
export interface RegistrarVendaRequest {
  clienteId: string | null;
  itens: ItemVendaRequest[];
  /** Desconto manual. */
  desconto: number;
  formaPagamento: FormaPagamentoCodigo;
  codigoCupom: string | null;
  pontosResgatar: number;
  entrega: DadosEntregaRequest | null;
  /** Identifica a tentativa de venda: repetir o envio não duplica a venda. */
  chaveIdempotencia: string;
}

/**
 * Dados enviados para calcular a prévia da venda.
 */
export interface CalcularVendaRequest {
  clienteId: string | null;
  itens: ItemVendaRequest[];
  codigoCupom: string | null;
  desconto: number;
  pontosResgatar: number;
}

/**
 * Linha calculada pela API. Um produto pode gerar duas linhas quando só parte
 * da quantidade cabe na oferta.
 */
export interface ItemPrecificado {
  produtoId: string;
  nomeProduto: string;
  quantidade: number;
  precoUnitario: number;
  precoOriginal: number | null;
  ofertaId: string | null;
  tituloOferta: string | null;
  subtotal: number;
  descontoOferta: number;
}

/**
 * Valores da venda calculados pela API: são os valores exibidos no caixa.
 */
export interface PrecificacaoVenda {
  itens: ItemPrecificado[];
  subtotalSemOfertas: number;
  descontoOfertas: number;
  subtotal: number;
  cupomId: string | null;
  codigoCupom: string | null;
  descontoCupom: number;
  mensagemCupom: string | null;
  descontoManual: number;
  pontosResgatados: number;
  descontoPontos: number;
  mensagemPontos: string | null;
  total: number;
  pontosGanhos: number;
  saldoPontosCliente: number;
  maximoPontosResgataveis: number;
  pontosMinimosResgate: number;
  valorPorPonto: number;
  avisos: string[];
}

/**
 * Códigos de forma de pagamento aceitos pela API.
 * 1 = Dinheiro, 2 = Cartão, 3 = PIX.
 */
export type FormaPagamentoCodigo = 1 | 2 | 3;