import type { CurrencySaveData } from "../save/saveTypes";

export function addGold(
  currencies: CurrencySaveData,
  amount: number,
): CurrencySaveData {
  const safeCurrentGold = Math.max(0, Math.floor(currencies.gold));
  const safeAmount = Math.max(0, Math.floor(Number.isFinite(amount) ? amount : 0));

  return {
    ...currencies,
    gold: safeCurrentGold + safeAmount,
  };
}
