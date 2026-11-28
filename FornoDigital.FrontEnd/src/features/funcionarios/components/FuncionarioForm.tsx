import { useState, type ChangeEvent, type FormEvent } from "react";
import type {
  CadastrarFuncionarioRequest,
  Funcionario,
  FuncionarioDadosRequest,
} from "../types/funcionario";
import {
  CONTA_ACESSO_VAZIA,
  criarContaAcessoRequest,
  validarContaAcesso,
  type ErrosContaAcesso,
  type ValoresContaAcesso,
} from "../utils/contaAcesso";
import { cpfValido } from "../utils/cpf";
import { CamposContaAcesso } from "./CamposContaAcesso";

interface FuncionarioFormProps {
  /** Funcionário em edição; null para um novo cadastro. */
  funcionario: Funcionario | null;
  salvando: boolean;
  onSubmit: (request: CadastrarFuncionarioRequest) => Promise<Funcionario>;
  onSuccess: (funcionario: Funcionario) => void;
  onCancel: () => void;
}

interface FuncionarioFormValues {
  nome: string;
  cpf: string;
  telefone: string;
  email: string;
  cargo: string;
  dataContratacao: string;
}

type CampoFormulario = keyof FuncionarioFormValues;
type ErrosFormulario = Partial<Record<CampoFormulario, string>>;

/**
 * Converte os dados existentes do funcionário para os valores iniciais dos campos.
 */
function criarValoresIniciais(
  funcionario: Funcionario | null,
): FuncionarioFormValues {
  return {
    nome: funcionario?.nome ?? "",
    cpf: funcionario?.cpf ?? "",
    telefone: funcionario?.telefone ?? "",
    email: funcionario?.email ?? "",
    cargo: funcionario?.cargo ?? "",
    dataContratacao: funcionario?.dataContratacao ?? "",
  };
}

/**
 * Retorna a data de hoje no formato yyyy-MM-dd, no fuso do navegador.
 */
function obterHoje(): string {
  const hoje = new Date();
  const mes = String(hoje.getMonth() + 1).padStart(2, "0");
  const dia = String(hoje.getDate()).padStart(2, "0");

  return `${hoje.getFullYear()}-${mes}-${dia}`;
}

/**
 * Valida os dados cadastrais com as mesmas regras da API.
 */
function validarFormulario(valores: FuncionarioFormValues): ErrosFormulario {
  const erros: ErrosFormulario = {};
  const cpfDigitos = valores.cpf.replace(/\D/g, "");
  const email = valores.email.trim();

  if (!valores.nome.trim()) {
    erros.nome = "Informe o nome do funcionário.";
  }

  if (valores.cpf.trim() && !cpfValido(cpfDigitos)) {
    erros.cpf = "Informe um CPF válido com 11 dígitos.";
  }

  if (email && !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)) {
    erros.email = "Informe um e-mail válido.";
  }

  if (valores.dataContratacao && valores.dataContratacao > obterHoje()) {
    erros.dataContratacao = "A data de contratação não pode estar no futuro.";
  }

  return erros;
}

/**
 * Converte um campo opcional em null quando estiver vazio.
 */
function converterOpcional(valor: string): string | null {
  return valor.trim() || null;
}

/**
 * Monta os dados cadastrais no formato esperado pela API.
 */
function criarDadosRequest(
  valores: FuncionarioFormValues,
): FuncionarioDadosRequest {
  return {
    nome: valores.nome.trim(),
    cpf: valores.cpf.replace(/\D/g, "") || null,
    telefone: converterOpcional(valores.telefone),
    email: converterOpcional(valores.email),
    cargo: converterOpcional(valores.cargo),
    dataContratacao: valores.dataContratacao || null,
  };
}

/**
 * Formulário de cadastro e edição de funcionários.
 * No cadastro, permite criar a conta de acesso junto com os dados do funcionário.
 * Na edição, altera somente os dados cadastrais; a conta é gerenciada em "Acesso".
 */
export function FuncionarioForm({
  funcionario,
  salvando,
  onSubmit,
  onSuccess,
  onCancel,
}: FuncionarioFormProps) {
  const [valores, setValores] = useState<FuncionarioFormValues>(() =>
    criarValoresIniciais(funcionario),
  );
  const [erros, setErros] = useState<ErrosFormulario>({});
  const [criarAcesso, setCriarAcesso] = useState(true);
  const [conta, setConta] = useState<ValoresContaAcesso>(CONTA_ACESSO_VAZIA);
  const [errosConta, setErrosConta] = useState<ErrosContaAcesso>({});

  const estaEditando = funcionario !== null;

  /**
   * Atualiza um campo e remove sua mensagem de validação anterior.
   */
  function handleChange(campo: CampoFormulario) {
    return (event: ChangeEvent<HTMLInputElement>) => {
      const novoValor = event.target.value;

      setValores((atuais) => ({ ...atuais, [campo]: novoValor }));
      setErros((atuais) => ({ ...atuais, [campo]: undefined }));
    };
  }

  /**
   * Atualiza os campos da conta e remove as mensagens dos campos alterados.
   */
  function alterarConta(alteracoes: Partial<ValoresContaAcesso>) {
    setConta((atual) => ({ ...atual, ...alteracoes }));
    setErrosConta((atuais) => {
      const proximos = { ...atuais };

      for (const campo of Object.keys(alteracoes) as (keyof ValoresContaAcesso)[]) {
        delete proximos[campo];
      }

      return proximos;
    });
  }

  /**
   * Renderiza a mensagem de validação de um campo, quando existir.
   */
  function renderizarErro(campo: CampoFormulario, id: string) {
    const mensagem = erros[campo];

    if (!mensagem) {
      return null;
    }

    return (
      <span className="client-field-error" id={id} role="alert">
        {mensagem}
      </span>
    );
  }

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();

    const errosEncontrados = validarFormulario(valores);
    const incluirConta = !estaEditando && criarAcesso;
    const errosContaEncontrados = incluirConta ? validarContaAcesso(conta) : {};

    setErros(errosEncontrados);
    setErrosConta(errosContaEncontrados);

    if (
      Object.keys(errosEncontrados).length > 0 ||
      Object.keys(errosContaEncontrados).length > 0
    ) {
      return;
    }

    try {
      const salvo = await onSubmit({
        ...criarDadosRequest(valores),
        conta: incluirConta ? criarContaAcessoRequest(conta) : null,
      });
      onSuccess(salvo);
    } catch {
      // A página apresenta a falha usando uma notificação SweetAlert2.
    }
  }

  return (
    <form className="client-form" onSubmit={handleSubmit} noValidate>
      <section className="panel client-form-panel">
        <p className="client-form-intro">
          Campos marcados com <span aria-hidden="true">*</span> são obrigatórios.
          Os demais podem ficar sem preenchimento.
        </p>

        <div className="client-form-section">
          <h3>Dados do funcionário</h3>

          <div className="client-form-grid">
            <label className="client-form-field client-form-field-wide" htmlFor="funcionario-nome">
              Nome <span aria-hidden="true">*</span>
              <input
                id="funcionario-nome"
                type="text"
                autoComplete="off"
                maxLength={150}
                value={valores.nome}
                onChange={handleChange("nome")}
                required
                aria-invalid={Boolean(erros.nome)}
                aria-describedby={erros.nome ? "funcionario-nome-error" : undefined}
              />
              {renderizarErro("nome", "funcionario-nome-error")}
            </label>

            <label className="client-form-field" htmlFor="funcionario-cargo">
              Cargo <span className="client-field-optional">(opcional)</span>
              <input
                id="funcionario-cargo"
                type="text"
                maxLength={80}
                placeholder="ex.: Atendente"
                value={valores.cargo}
                onChange={handleChange("cargo")}
              />
            </label>

            <label className="client-form-field" htmlFor="funcionario-contratacao">
              Data de contratação{" "}
              <span className="client-field-optional">(opcional)</span>
              <input
                id="funcionario-contratacao"
                type="date"
                max={obterHoje()}
                value={valores.dataContratacao}
                onChange={handleChange("dataContratacao")}
                aria-invalid={Boolean(erros.dataContratacao)}
                aria-describedby={
                  erros.dataContratacao ? "funcionario-contratacao-error" : undefined
                }
              />
              {renderizarErro("dataContratacao", "funcionario-contratacao-error")}
            </label>

            <label className="client-form-field" htmlFor="funcionario-cpf">
              CPF <span className="client-field-optional">(opcional)</span>
              <input
                id="funcionario-cpf"
                type="text"
                inputMode="numeric"
                autoComplete="off"
                maxLength={14}
                value={valores.cpf}
                onChange={handleChange("cpf")}
                aria-invalid={Boolean(erros.cpf)}
                aria-describedby={erros.cpf ? "funcionario-cpf-error" : undefined}
              />
              {renderizarErro("cpf", "funcionario-cpf-error")}
            </label>

            <label className="client-form-field" htmlFor="funcionario-telefone">
              Telefone <span className="client-field-optional">(opcional)</span>
              <input
                id="funcionario-telefone"
                type="tel"
                inputMode="tel"
                maxLength={20}
                value={valores.telefone}
                onChange={handleChange("telefone")}
              />
            </label>

            <label className="client-form-field client-form-field-wide" htmlFor="funcionario-email">
              E-mail <span className="client-field-optional">(opcional)</span>
              <input
                id="funcionario-email"
                type="email"
                maxLength={254}
                value={valores.email}
                onChange={handleChange("email")}
                aria-invalid={Boolean(erros.email)}
                aria-describedby={erros.email ? "funcionario-email-error" : undefined}
              />
              {renderizarErro("email", "funcionario-email-error")}
            </label>
          </div>
        </div>

        {!estaEditando && (
          <div className="client-form-section">
            <h3>Acesso ao sistema</h3>

            <label className="employee-checkbox" htmlFor="funcionario-criar-acesso">
              <input
                id="funcionario-criar-acesso"
                type="checkbox"
                checked={criarAcesso}
                onChange={(event) => setCriarAcesso(event.target.checked)}
              />
              Criar o acesso ao sistema agora
            </label>

            {criarAcesso ? (
              <CamposContaAcesso
                idBase="funcionario-conta"
                valores={conta}
                erros={errosConta}
                desabilitado={salvando}
                onChange={alterarConta}
              />
            ) : (
              <p className="client-form-intro">
                O funcionário será cadastrado sem acesso. A conta pode ser criada depois, em
                "Acesso".
              </p>
            )}
          </div>
        )}

        <div className="client-form-actions">
          <button
            className="sale-secondary-button"
            type="button"
            onClick={onCancel}
            disabled={salvando}
          >
            Cancelar
          </button>

          <button className="sale-primary-button" type="submit" disabled={salvando}>
            {salvando
              ? "Salvando..."
              : estaEditando
                ? "Salvar alterações"
                : "Cadastrar funcionário"}
          </button>
        </div>
      </section>
    </form>
  );
}
