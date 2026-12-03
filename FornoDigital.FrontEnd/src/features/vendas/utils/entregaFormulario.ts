/**
 * Campos da entrega editados no caixa (sempre como texto).
 */
export interface DadosEntregaFormulario {
  cep: string;
  rua: string;
  numero: string;
  complemento: string;
  bairro: string;
  cidade: string;
  referencia: string;
  telefoneContato: string;
  observacoes: string;
  entregadorId: string;
}

export const ENTREGA_VAZIA: DadosEntregaFormulario = {
  cep: "",
  rua: "",
  numero: "",
  complemento: "",
  bairro: "",
  cidade: "",
  referencia: "",
  telefoneContato: "",
  observacoes: "",
  entregadorId: "",
};

/** Campos obrigatórios da entrega, com o nome exibido na mensagem. */
export const CAMPOS_OBRIGATORIOS_ENTREGA: { campo: keyof DadosEntregaFormulario; rotulo: string }[] = [
  { campo: "rua", rotulo: "rua" },
  { campo: "numero", rotulo: "número" },
  { campo: "bairro", rotulo: "bairro" },
  { campo: "cidade", rotulo: "cidade" },
  { campo: "telefoneContato", rotulo: "telefone para contato" },
];
