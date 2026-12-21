import { measure } from './measure';

describe('measure', () => {
  // célula de 70 px = 1,5 m
  const scale = { cellPx: 70, perCell: 1.5, unit: 'm' };
  const o = { x: 0, y: 0 };

  it('régua: 5 células = 7,5 m', () => {
    const m = measure('ruler', o, { x: 350, y: 0 }, scale);
    expect(m.lines[0]).toBe('7.5 m');
    expect(m.lines[1]).toBe('5 cells');
  });

  it('círculo: raio de 2 células = Ø 6 m, área ≈ 28,27 m²', () => {
    const m = measure('circle', o, { x: 140, y: 0 }, scale);
    expect(m.lines[0]).toBe('Ø 6 m');
    expect(m.lines[1]).toBe('Area 28.27 m²');
    expect(m.lines[2]).toBe('Perim. 18.85 m');
  });

  it('quadrado: 2×3 células = 3×4,5 m, área 13,5 m²', () => {
    const m = measure('square', o, { x: 140, y: 210 }, scale);
    expect(m.lines[0]).toBe('3 × 4.5 m');
    expect(m.lines[1]).toBe('Area 13.5 m²');
    expect(m.lines[2]).toBe('Perim. 15 m');
  });

  it('cone: comprimento 4 células (6 m) → área 18 m²', () => {
    const m = measure('cone', o, { x: 280, y: 0 }, scale);
    expect(m.lines[0]).toBe('Length 6 m');
    expect(m.lines[1]).toBe('Area 18 m²');
    expect(m.polygon.length).toBe(3);
  });
});
