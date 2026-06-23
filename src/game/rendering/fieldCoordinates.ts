const FIELD_COORDINATE_WIDTH = 760;

export function getFieldXPercent(x: number): number {
  const normalized = (x / FIELD_COORDINATE_WIDTH) * 100;

  return Math.max(0, Math.min(100, normalized));
}
