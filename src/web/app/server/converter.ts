const UNIT_TO_ML: Record<string, number> = {
  oz: 29.5735,
  cl: 10,
  ml: 1,
  tsp: 4.92892,
  tbsp: 14.7868,
};


export function parseOzMeasure(measure: string | null | undefined): number | null {
  if (!measure) return null;

  // Match whole numbers, mixed fractions ("1 1/2"), simple fractions ("1/2"), or decimals ("1.5")
  const match = measure.trim().match(/^(\d+(?:\.\d+)?)(?:\s+(\d+)\/(\d+))?$|^(\d+)\/(\d+)$/);
  if (!match) return null;

  // Case 1: Simple fraction like "1/2"
  if (match[4] && match[5]) {
    const denominator = Number(match[5]);
    return denominator !== 0 ? Number(match[4]) / denominator : null;
  }

  // Case 2: Whole/decimal number, optionally followed by a fraction like "1 1/2"
  const whole = Number(match[1]);
  if (match[2] && match[3]) {
    const denominator = Number(match[3]);
    return denominator !== 0 ? whole + Number(match[2]) / denominator : null;
  }

  return whole;
}


export function parseMeasureToMl(raw: string | null | undefined): number | null {
  if (!raw) return null;

  const cleaned = raw.trim().toLowerCase();
  const unitMatch = cleaned.match(/\b(oz|cl|ml|tsp|tbsp)\b/);
  const numberPart = cleaned.replace(/\b(oz|cl|ml|tsp|tbsp)\b.*$/, "").trim();

  const amount = parseOzMeasure(numberPart);
  if (amount === null) return null;

  const multiplier = unitMatch ? UNIT_TO_ML[unitMatch[1]] ?? 1 : 1;
  return Number((amount * multiplier).toFixed(2));
}