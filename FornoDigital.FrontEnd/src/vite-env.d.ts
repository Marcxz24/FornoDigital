/// <reference types="vite/client" />

/**
 * Define a estrutura das variáveis de ambiente personalizadas expostas 
 * pela aplicação através do Vite.
 */
interface ImportMetaEnv {
  /**
   * URL base da API (opcional). Deixe vazia para usar a mesma origem do frontend,
   * como no proxy do Vite em desenvolvimento; necessária para o cookie de sessão.
   */
  readonly VITE_API_BASE_URL?: string;
  /** Endereço da API usado pelo proxy de desenvolvimento do Vite (padrão: https://localhost:7199). */
  readonly VITE_API_PROXY_TARGET?: string;
}

/**
 * Estende a interface padrão <see cref="ImportMeta"/> do Vite para incluir 
 * as tipagens das variáveis de ambiente personalizadas do projeto.
 */
interface ImportMeta {
  /** Objeto contendo as variáveis de ambiente disponíveis. */
  readonly env: ImportMetaEnv;
}