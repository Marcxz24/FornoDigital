/**
 * Endereço base da API. Quando a variável não está definida (padrão), as chamadas
 * usam a mesma origem do frontend: em desenvolvimento, o proxy do Vite repassa
 * "/api" para a API. Assim o cookie de sessão é tratado como do próprio site.
 */
const API_BASE_URL = (import.meta.env.VITE_API_BASE_URL?.trim() ?? "").replace(
  /\/+$/,
  "",
);

/**
 * Rotas de autenticação: uma resposta 401 delas não significa sessão expirada
 * (por exemplo, senha incorreta no login).
 */
const PREFIXO_ROTAS_AUTENTICACAO = "/api/auth/";

/**
 * Erro de uma requisição HTTP, com o status devolvido pela API.
 */
export class ErroHttp extends Error {
  readonly status: number;

  constructor(status: number, mensagem: string) {
    super(mensagem);
    this.name = "ErroHttp";
    this.status = status;
  }
}

let aoExpirarSessao: (() => void) | null = null;

/**
 * Registra a função chamada quando a API responde 401 fora das rotas de autenticação,
 * indicando que a sessão expirou ou foi encerrada (por exemplo, funcionário desativado).
 * Retorna uma função que remove o registro.
 */
export function definirAoExpirarSessao(callback: () => void): () => void {
  aoExpirarSessao = callback;

  return () => {
    if (aoExpirarSessao === callback) {
      aoExpirarSessao = null;
    }
  };
}

/**
 * Tenta extrair uma mensagem útil do corpo de uma resposta HTTP com erro.
 * Também considera o formato de erros de validação do ASP.NET.
 */
async function getErrorMessage(response: Response): Promise<string> {
  const fallbackMessage =
    response.status === 401
      ? "Sua sessão expirou. Entre novamente."
      : response.status === 403
        ? "Você não tem permissão para realizar esta ação."
        : response.status === 429
          ? "Muitas tentativas em pouco tempo. Aguarde um minuto e tente novamente."
          : `A requisição falhou (HTTP ${response.status}).`;
  const responseText = await response.text();

  if (!responseText) {
    return fallbackMessage;
  }

  try {
    const body: unknown = JSON.parse(responseText);

    if (typeof body !== "object" || body === null) {
      return fallbackMessage;
    }

    const errorBody = body as Record<string, unknown>;

    if (typeof errorBody.detail === "string") {
      return errorBody.detail;
    }

    if (typeof errorBody.message === "string") {
      return errorBody.message;
    }

    // Erros de validação vêm antes do título, que no ASP.NET é genérico
    // ("One or more validation errors occurred.").
    const errors = errorBody.errors;

    if (typeof errors === "object" && errors !== null) {
      const messages = Object.values(errors as Record<string, unknown>)
        .flatMap((value) => (Array.isArray(value) ? value : [value]))
        .filter((value): value is string => typeof value === "string");

      if (messages.length > 0) {
        return messages.join(" ");
      }
    }

    if (typeof errorBody.title === "string") {
      return errorBody.title;
    }
  } catch {
    // Se o corpo não for JSON, usa a mensagem HTTP padrão abaixo.
  }

  return fallbackMessage;
}

/**
 * Envia a requisição incluindo o cookie de sessão e transforma respostas
 * de erro em {@link ErroHttp}. Um 401 fora das rotas de autenticação
 * avisa a aplicação de que a sessão terminou.
 */
async function send(path: string, options: RequestInit): Promise<Response> {
  const response = await fetch(`${API_BASE_URL}${path}`, {
    ...options,
    credentials: "same-origin",
  });

  if (!response.ok) {
    const mensagem = await getErrorMessage(response);

    if (response.status === 401 && !path.startsWith(PREFIXO_ROTAS_AUTENTICACAO)) {
      aoExpirarSessao?.();
    }

    throw new ErroHttp(response.status, mensagem);
  }

  return response;
}

/**
 * Faz uma requisição que espera uma resposta JSON.
 */
async function requestJson<T>(
  path: string,
  options: RequestInit,
): Promise<T> {
  const response = await send(path, options);

  return (await response.json()) as T;
}

/**
 * Faz uma requisição que não espera conteúdo na resposta, como DELETE 204.
 */
async function requestNoContent(
  path: string,
  options: RequestInit,
): Promise<void> {
  await send(path, options);
}

/**
 * Realiza uma requisição GET que espera receber JSON.
 */
export function getJson<T>(path: string): Promise<T> {
  return requestJson<T>(path, {
    method: "GET",
    headers: {
      Accept: "application/json",
    },
  });
}

/**
 * Realiza uma requisição GET que pode não ter conteúdo:
 * devolve null quando a API responde 204 (No Content).
 */
export async function getJsonOuNulo<T>(path: string): Promise<T | null> {
  const response = await send(path, {
    method: "GET",
    headers: {
      Accept: "application/json",
    },
  });

  if (response.status === 204) {
    return null;
  }

  return (await response.json()) as T;
}

/**
 * Realiza uma requisição POST enviando o corpo como JSON e esperando JSON na resposta.
 */
export function postJson<TRequest, TResponse>(
  path: string,
  body: TRequest,
): Promise<TResponse> {
  return requestJson<TResponse>(path, {
    method: "POST",
    headers: {
      Accept: "application/json",
      "Content-Type": "application/json",
    },
    body: JSON.stringify(body),
  });
}

/**
 * Realiza uma requisição POST enviando o corpo como JSON, sem esperar corpo na resposta (204).
 */
export function postNoContent<TRequest>(
  path: string,
  body: TRequest,
): Promise<void> {
  return requestNoContent(path, {
    method: "POST",
    headers: {
      Accept: "application/json",
      "Content-Type": "application/json",
    },
    body: JSON.stringify(body),
  });
}

/**
 * Realiza uma requisição PUT enviando o corpo como JSON e esperando JSON na resposta.
 */
export function putJson<TRequest, TResponse>(
  path: string,
  body: TRequest,
): Promise<TResponse> {
  return requestJson<TResponse>(path, {
    method: "PUT",
    headers: {
      Accept: "application/json",
      "Content-Type": "application/json",
    },
    body: JSON.stringify(body),
  });
}

/**
 * Realiza uma requisição PATCH enviando o corpo como JSON
 * e esperando receber a resposta JSON da API.
 */
export function patchJson<TRequest, TResponse>(
  path: string,
  body: TRequest,
): Promise<TResponse> {
  return requestJson<TResponse>(path, {
    method: "PATCH",
    headers: {
      Accept: "application/json",
      "Content-Type": "application/json",
    },
    body: JSON.stringify(body),
  });
}

/**
 * Realiza uma requisição DELETE que não espera corpo na resposta.
 */
export function deleteRequest(path: string): Promise<void> {
  return requestNoContent(path, {
    method: "DELETE",
    headers: {
      Accept: "application/json",
    },
  });
}