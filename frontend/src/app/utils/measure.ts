import { MeasureMode } from '../interfaces/board.model';
import { Point } from './visibility';

export interface MeasureScale {
  /** Tamanho da célula em pixels da imagem. */
  cellPx: number;
  /** Quanto cada célula vale no jogo (ex.: 1.5). */
  perCell: number;
  unit: string;
}

export interface Measurement {
  mode: Exclude<MeasureMode, 'off'>;
  /** Linhas de texto a exibir ao lado da figura. */
  lines: string[];
  /** Ponto (em px do mapa) onde ancorar o texto. */
  anchor: Point;
  /** Vértices do polígono (quadrado/cone); vazio para régua e círculo. */
  polygon: Point[];
  /** Raio em px (círculo). */
  radiusPx: number;
}

/** Cone no estilo D&D 5e: a largura da base é igual ao comprimento (ângulo ≈ 53°). */
export const CONE_WIDTH_RATIO = 1;

export function formatNumber(value: number): string {
  const rounded = Math.round(value * 100) / 100;
  return Number.isInteger(rounded) ? String(rounded) : rounded.toFixed(2).replace(/0+$/, '').replace(/\.$/, '');
}

export function measure(
  mode: Exclude<MeasureMode, 'off'>,
  a: Point,
  b: Point,
  scale: MeasureScale
): Measurement {
  const unitsPerPx = scale.cellPx > 0 ? scale.perCell / scale.cellPx : 0;
  const len = (px: number) => px * unitsPerPx;
  const fmt = (v: number) => `${formatNumber(v)} ${scale.unit}`;
  const fmt2 = (v: number) => `${formatNumber(v)} ${scale.unit}²`;
  const distPx = Math.hypot(b.x - a.x, b.y - a.y);

  switch (mode) {
    case 'ruler': {
      const cells = scale.cellPx > 0 ? distPx / scale.cellPx : 0;
      return {
        mode,
        lines: [fmt(len(distPx)), `${formatNumber(cells)} cells`],
        anchor: { x: (a.x + b.x) / 2, y: (a.y + b.y) / 2 },
        polygon: [],
        radiusPx: 0,
      };
    }
    case 'circle': {
      const r = len(distPx);
      return {
        mode,
        lines: [`Ø ${fmt(2 * r)}`, `Area ${fmt2(Math.PI * r * r)}`, `Perim. ${fmt(2 * Math.PI * r)}`],
        anchor: { x: a.x + distPx, y: a.y },
        polygon: [],
        radiusPx: distPx,
      };
    }
    case 'square': {
      const w = len(Math.abs(b.x - a.x));
      const h = len(Math.abs(b.y - a.y));
      return {
        mode,
        lines: [`${formatNumber(w)} × ${formatNumber(h)} ${scale.unit}`, `Area ${fmt2(w * h)}`, `Perim. ${fmt(2 * (w + h))}`],
        anchor: { x: Math.max(a.x, b.x), y: Math.min(a.y, b.y) },
        polygon: [a, { x: b.x, y: a.y }, b, { x: a.x, y: b.y }],
        radiusPx: 0,
      };
    }
    case 'cone': {
      const L = len(distPx);
      const base = L * CONE_WIDTH_RATIO;
      const side = Math.hypot(L, base / 2);
      // base perpendicular ao eixo apex→alvo
      const ux = distPx > 0 ? (b.x - a.x) / distPx : 1;
      const uy = distPx > 0 ? (b.y - a.y) / distPx : 0;
      const half = (distPx * CONE_WIDTH_RATIO) / 2;
      const p1 = { x: b.x - uy * half, y: b.y + ux * half };
      const p2 = { x: b.x + uy * half, y: b.y - ux * half };
      return {
        mode,
        lines: [`Length ${fmt(L)}`, `Area ${fmt2((L * base) / 2)}`, `Perim. ${fmt(2 * side + base)}`],
        anchor: { x: Math.max(p1.x, p2.x, b.x), y: Math.min(p1.y, p2.y, b.y) },
        polygon: [a, p1, p2],
        radiusPx: 0,
      };
    }
  }
}
