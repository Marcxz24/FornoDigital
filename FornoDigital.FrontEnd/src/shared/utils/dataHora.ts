/**
 * Converte uma data UTC (ISO) para o valor aceito por um campo datetime-local,
 * no fuso horário do navegador.
 */
export function paraCampoDataHora(iso: string | null | undefined): string {
  if (!iso) {
    return "";
  }

  const data = new Date(iso);

  if (Number.isNaN(data.getTime())) {
    return "";
  }

  const deslocamento = data.getTimezoneOffset() * 60_000;

  return new Date(data.getTime() - deslocamento).toISOString().slice(0, 16);
}

/**
 * Converte o valor de um campo datetime-local (horário local) para ISO em UTC.
 * Retorna null quando o campo está vazio ou inválido.
 */
export function deCampoDataHora(valor: string): string | null {
  if (!valor) {
    return null;
  }

  const data = new Date(valor);

  return Number.isNaN(data.getTime()) ? null : data.toISOString();
}

/**
 * Converte o valor de um campo date (dia local) para o início desse dia em UTC (ISO).
 * Com somarDias = 1, devolve o início do dia seguinte (fim exclusivo de um período).
 */
export function inicioDoDiaUtc(valor: string, somarDias = 0): string | null {
  if (!valor) {
    return null;
  }

  const [ano, mes, dia] = valor.split("-").map(Number);

  if (!ano || !mes || !dia) {
    return null;
  }

  return new Date(ano, mes - 1, dia + somarDias).toISOString();
}
