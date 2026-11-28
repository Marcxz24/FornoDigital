/**
 * Calcula um dígito verificador do CPF a partir dos primeiros dígitos.
 */
function calcularDigito(cpf: string, quantidade: number): number {
  let soma = 0;

  for (let indice = 0; indice < quantidade; indice += 1) {
    soma += Number(cpf[indice]) * (quantidade + 1 - indice);
  }

  const resto = soma % 11;

  return resto < 2 ? 0 : 11 - resto;
}

/**
 * Confere se o CPF (somente dígitos) é válido, com a mesma regra usada pela API.
 */
export function cpfValido(cpf: string): boolean {
  if (!/^\d{11}$/.test(cpf) || /^(\d)\1{10}$/.test(cpf)) {
    return false;
  }

  return (
    calcularDigito(cpf, 9) === Number(cpf[9]) &&
    calcularDigito(cpf, 10) === Number(cpf[10])
  );
}
