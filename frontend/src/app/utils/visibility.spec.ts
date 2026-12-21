import { pointInPolygon, visibilityPolygon } from './visibility';

describe('visibility', () => {
  const origin = { x: 0, y: 0 };

  it('sem obstáculos, enxerga todo o círculo', () => {
    const poly = visibilityPolygon(origin, 100, []);
    expect(pointInPolygon({ x: 90, y: 0 }, poly)).toBeTrue();
    expect(pointInPolygon({ x: 0, y: -90 }, poly)).toBeTrue();
    expect(pointInPolygon({ x: 120, y: 0 }, poly)).toBeFalse();
  });

  it('um muro bloqueia a visão atrás dele', () => {
    const wall = { x1: 50, y1: -100, x2: 50, y2: 100 };
    const poly = visibilityPolygon(origin, 200, [wall]);
    expect(pointInPolygon({ x: 30, y: 0 }, poly)).toBeTrue();
    expect(pointInPolygon({ x: 80, y: 0 }, poly)).toBeFalse();
  });

  it('é possível enxergar pelos lados do muro', () => {
    const wall = { x1: 50, y1: -20, x2: 50, y2: 20 };
    const poly = visibilityPolygon(origin, 200, [wall]);
    expect(pointInPolygon({ x: 80, y: 90 }, poly)).toBeTrue();
  });

  it('raio zero não enxerga nada', () => {
    expect(visibilityPolygon(origin, 0, [])).toEqual([]);
  });
});
