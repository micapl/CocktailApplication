const UNIT_TO_ML: Record<string, number> = {
  // Metric
  ml: 1,
  milliliter: 1,
  milliliters: 1,
  millilitre: 1,
  millilitres: 1,
  cl: 10,
  centiliter: 10,
  centiliters: 10,
  centilitre: 10,
  centilitres: 10,
  dl: 100,
  deciliter: 100,
  deciliters: 100,
  decilitre: 100,
  decilitres: 100,
  l: 1000,
  liter: 1000,
  liters: 1000,
  litre: 1000,
  litres: 1000,

  // US / Imperial volume
  "fl. oz": 29.5735,
  "fl oz": 29.5735,
  oz: 29.5735,
  ounce: 29.5735,
  ounces: 29.5735,
  cup: 236.588,
  cups: 236.588,
  pint: 473.176,
  pints: 473.176,
  qt: 946.353,
  quart: 946.353,
  quarts: 946.353,
  gal: 3785.41,
  gallon: 3785.41,
  gallons: 3785.41,

  // Spoons
  tsp: 4.92892,
  tsps: 4.92892,
  teaspoon: 4.92892,
  teaspoons: 4.92892,
  tbsp: 14.7868,
  tbsps: 14.7868,
  tblsp: 14.7868,
  tablespoon: 14.7868,
  tablespoons: 14.7868,

  // Bar measures
  drop: 0.06485,
  drops: 0.06485,
  dash: 0.61611,
  dashes: 0.61611,
  splash: 5.9,
  splashes: 5.9,
  shot: 44.36,
  shots: 44.36,
  jigger: 44.36,
  jiggers: 44.36,
};
const UNIT_REGEX = new RegExp(`\\b(${Object.keys(UNIT_TO_ML).join("|")})\\b`, "i");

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


export function parseMeasureToMl(raw: string | null | undefined, drinkAmount : number): number | string | null {
  if (!raw) return null;

  const trimmed = raw.trim();
  const rangeUnitMatch = trimmed.match(UNIT_REGEX);
  const rangeNumberPart = rangeUnitMatch
    ? trimmed.slice(0, rangeUnitMatch.index).trim()
    : trimmed;
  const rangeMatch = rangeNumberPart.match(/^(\d+(?:\.\d+)?)-(\d+(?:\.\d+)?)$/);

  if (rangeMatch && rangeUnitMatch) {
    const multiplier = UNIT_TO_ML[rangeUnitMatch[1].toLowerCase()];
    const minimum = Number((Number(rangeMatch[1]) * multiplier * drinkAmount).toFixed(2));
    const maximum = Number((Number(rangeMatch[2]) * multiplier * drinkAmount).toFixed(2));
    const suffix = trimmed.slice(rangeUnitMatch.index! + rangeUnitMatch[0].length).trim();
    return `${minimum}-${maximum} ml${suffix ? ` ${suffix}` : ""}`;
  }

  const cleaned = raw.trim();
  const unitMatch = cleaned.match(UNIT_REGEX);
  const numberPart = unitMatch? cleaned.slice(0, unitMatch.index).trim(): cleaned;

  const amount = parseOzMeasure(numberPart);
  if (amount === null) {
    if (unitMatch?.[1].toLowerCase() === "dash" && numberPart === "") {
      const suffix = cleaned.slice(unitMatch.index! + unitMatch[0].length).trim();
      const dashInMl = +(UNIT_TO_ML.dash * drinkAmount).toFixed(2);
      return `${dashInMl} ml${suffix ? ` ${suffix}` : ""}`;
    }
    return `${raw}`;
  }

  if (!unitMatch) {
    return `${+(amount * drinkAmount).toFixed(2)}`;
  }

  const multiplier = UNIT_TO_ML[unitMatch[1].toLowerCase()] ?? 1;
  return +(amount * multiplier * drinkAmount).toFixed(2) + " ml";
}

export function parsedToNumber(value: number | string | null | undefined): number | undefined {
  if (typeof value === "number") {
    return Number.isFinite(value) ? value : undefined;
  }

  if (!value) return undefined;

  const trimmed = value.trim();
  const amountMatch = trimmed.match(
    /^(\d+(?:\.\d+)?(?:\s+\d+\/\d+)?|\d+\/\d+)(?:\s*(?:-\s*|\bor\b\s*)(\d+(?:\.\d+)?(?:\s+\d+\/\d+)?|\d+\/\d+))?/i,
  );
  if (!amountMatch) return undefined;

  const firstAmount = parseOzMeasure(amountMatch[1]);
  if (firstAmount === null) return undefined;

  if (!amountMatch[2]) return firstAmount;

  const secondAmount = parseOzMeasure(amountMatch[2]);
  return secondAmount === null ? undefined : (firstAmount + secondAmount) / 2;
}