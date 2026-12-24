export interface Point {
  x: number;
  y: number;
}

export interface Segment {
  x1: number;
  y1: number;
  x2: number;
  y2: number;
}

const EPSILON = 1e-4;

/**
 * Polígono de visibilidade de um ponto, limitado a um círculo de `radius`.
 *
 * Varredura angular: lança raios em direção a cada ponta de segmento (com um pequeno desvio para
 * enxergar "pelos cantos") e em passos regulares (para o contorno do círculo ficar redondo) e
 * guarda a interseção mais próxima de cada raio com os segmentos que bloqueiam visão.
 */
export function visibilityPolygon(
  origin: Point,
  radius: number,
  blockers: readonly Segment[],
  circleStepDeg = 4
): Point[] {
  if (radius <= 0) return [];

  const near = blockers.filter((s) => distanceToSegment(origin, s) <= radius);

  const angles = new Set<number>();
  const step = (circleStepDeg * Math.PI) / 180;
  for (let a = -Math.PI; a < Math.PI; a += step) angles.add(a);

  for (const s of near) {
    for (const p of [
      { x: s.x1, y: s.y1 },
      { x: s.x2, y: s.y2 },
    ]) {
      const a = Math.atan2(p.y - origin.y, p.x - origin.x);
      angles.add(a - EPSILON);
      angles.add(a);
      angles.add(a + EPSILON);
    }
  }

  return [...angles]
    .sort((a, b) => a - b)
    .map((angle) => {
      const dx = Math.cos(angle);
      const dy = Math.sin(angle);
      let dist = radius;
      for (const s of near) {
        const t = raySegmentDistance(origin, dx, dy, s);
        if (t !== null && t < dist) dist = t;
      }
      return { x: origin.x + dx * dist, y: origin.y + dy * dist };
    });
}

/** Distância ao longo do raio até o segmento, ou null se não houver interseção. */
function raySegmentDistance(o: Point, dx: number, dy: number, s: Segment): number | null {
  const sx = s.x2 - s.x1;
  const sy = s.y2 - s.y1;
  const denom = dx * sy - dy * sx;
  if (Math.abs(denom) < 1e-12) return null; // paralelos

  const ox = s.x1 - o.x;
  const oy = s.y1 - o.y;
  const t = (ox * sy - oy * sx) / denom; // distância no raio
  const u = (ox * dy - oy * dx) / denom; // posição no segmento (0..1)

  return t >= 0 && u >= -EPSILON && u <= 1 + EPSILON ? t : null;
}

function distanceToSegment(p: Point, s: Segment): number {
  const sx = s.x2 - s.x1;
  const sy = s.y2 - s.y1;
  const lenSq = sx * sx + sy * sy;
  const t = lenSq === 0 ? 0 : Math.max(0, Math.min(1, ((p.x - s.x1) * sx + (p.y - s.y1) * sy) / lenSq));
  return Math.hypot(p.x - (s.x1 + t * sx), p.y - (s.y1 + t * sy));
}

export function pointInPolygon(p: Point, polygon: readonly Point[]): boolean {
  let inside = false;
  for (let i = 0, j = polygon.length - 1; i < polygon.length; j = i++) {
    const a = polygon[i];
    const b = polygon[j];
    if (a.y > p.y !== b.y > p.y && p.x < ((b.x - a.x) * (p.y - a.y)) / (b.y - a.y) + a.x) {
      inside = !inside;
    }
  }
  return inside;
}

export function polygonToSvgPoints(polygon: readonly Point[]): string {
  return polygon.map((p) => `${p.x.toFixed(1)},${p.y.toFixed(1)}`).join(' ');
}
