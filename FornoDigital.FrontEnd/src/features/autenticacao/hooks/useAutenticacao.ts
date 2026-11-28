import { useContext } from "react";
import {
  ContextoAutenticacao,
  type ValorAutenticacao,
} from "../context/contextoAutenticacao";

/**
 * Retorna a sessão atual e as ações de login, logout e troca de senha.
 */
export function useAutenticacao(): ValorAutenticacao {
  const valor = useContext(ContextoAutenticacao);

  if (!valor) {
    throw new Error("useAutenticacao deve ser usado dentro de AuthProvider.");
  }

  return valor;
}
