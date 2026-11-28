/**
 * Regras da política de senha aplicada pela API (ASP.NET Core Identity).
 * A validação aqui só orienta o preenchimento; a API sempre valida novamente.
 */
export const REGRAS_SENHA: readonly {
  descricao: string;
  atende: (senha: string) => boolean;
}[] = [
  { descricao: "Pelo menos 8 caracteres", atende: (senha) => senha.length >= 8 },
  { descricao: "Uma letra maiúscula", atende: (senha) => /[A-Z]/.test(senha) },
  { descricao: "Uma letra minúscula", atende: (senha) => /[a-z]/.test(senha) },
  { descricao: "Um número", atende: (senha) => /\d/.test(senha) },
  {
    descricao: "Pelo menos 4 caracteres diferentes",
    atende: (senha) => new Set(senha).size >= 4,
  },
];

/**
 * Informa se a senha atende a todas as regras da política.
 */
export function senhaAtendePolitica(senha: string): boolean {
  return REGRAS_SENHA.every((regra) => regra.atende(senha));
}

const LETRAS_MAIUSCULAS = "ABCDEFGHJKLMNPQRSTUVWXYZ";
const LETRAS_MINUSCULAS = "abcdefghijkmnopqrstuvwxyz";
const NUMEROS = "23456789";

/**
 * Sorteia um caractere do conjunto usando o gerador criptográfico do navegador.
 */
function sortear(caracteres: string): string {
  const indice = crypto.getRandomValues(new Uint32Array(1))[0] % caracteres.length;

  return caracteres[indice];
}

/**
 * Gera uma senha temporária de 12 caracteres que atende à política.
 * Caracteres parecidos (como O e 0, l e 1) são evitados para facilitar o repasse.
 */
export function gerarSenhaTemporaria(): string {
  const todos = LETRAS_MAIUSCULAS + LETRAS_MINUSCULAS + NUMEROS;

  for (;;) {
    const caracteres = [
      sortear(LETRAS_MAIUSCULAS),
      sortear(LETRAS_MINUSCULAS),
      sortear(NUMEROS),
      ...Array.from({ length: 9 }, () => sortear(todos)),
    ];

    // Embaralha para que as posições dos tipos de caractere variem.
    for (let indice = caracteres.length - 1; indice > 0; indice -= 1) {
      const destino = crypto.getRandomValues(new Uint32Array(1))[0] % (indice + 1);
      [caracteres[indice], caracteres[destino]] = [caracteres[destino], caracteres[indice]];
    }

    const senha = caracteres.join("");

    if (senhaAtendePolitica(senha)) {
      return senha;
    }
  }
}
