import { Component, input } from '@angular/core';
import { Measurement } from '../../../../../utils/measure';
import { Point } from '../../../../../utils/visibility';

/**
 * Desenha uma figura de régua (linha, círculo, retângulo ou cone) com o texto ao lado.
 * Usado como `<svg:g app-measure-figure>` dentro de um <svg>; por isso o template usa o prefixo `svg:`.
 * O tamanho dos traços e do texto é dividido pela escala da câmera para ficar constante na tela.
 */
@Component({
  selector: '[app-measure-figure]',
  standalone: true,
  template: `
    @switch (m().mode) {
      @case ('ruler') {
        <svg:line
          [attr.x1]="start().x" [attr.y1]="start().y" [attr.x2]="end().x" [attr.y2]="end().y"
          [attr.stroke]="color()" [attr.stroke-width]="2.5 / scale()" stroke-linecap="round" />
        <svg:circle [attr.cx]="start().x" [attr.cy]="start().y" [attr.r]="4 / scale()" [attr.fill]="color()" />
        <svg:circle [attr.cx]="end().x" [attr.cy]="end().y" [attr.r]="4 / scale()" [attr.fill]="color()" />
      }
      @case ('circle') {
        <svg:circle
          [attr.cx]="start().x" [attr.cy]="start().y" [attr.r]="m().radiusPx"
          [attr.stroke]="color()" [attr.stroke-width]="2.5 / scale()" [attr.fill]="color()" fill-opacity="0.14" />
        <svg:line
          [attr.x1]="start().x" [attr.y1]="start().y" [attr.x2]="end().x" [attr.y2]="end().y"
          [attr.stroke]="color()" [attr.stroke-width]="1.5 / scale()"
          [attr.stroke-dasharray]="6 / scale() + ' ' + 5 / scale()" />
        <svg:circle [attr.cx]="start().x" [attr.cy]="start().y" [attr.r]="4 / scale()" [attr.fill]="color()" />
      }
      @default {
        <svg:polygon
          [attr.points]="points()" [attr.stroke]="color()" [attr.stroke-width]="2.5 / scale()"
          [attr.fill]="color()" fill-opacity="0.14" stroke-linejoin="round" />
        <svg:circle [attr.cx]="start().x" [attr.cy]="start().y" [attr.r]="4 / scale()" [attr.fill]="color()" />
      }
    }

    <!-- Texto discreto ao lado da figura -->
    <svg:text
      [attr.x]="m().anchor.x + 10 / scale()" [attr.y]="m().anchor.y"
      [attr.font-size]="12 / scale()" fill="#fff" stroke="rgba(0,0,0,0.85)"
      [attr.stroke-width]="3 / scale()" paint-order="stroke" font-weight="600"
      style="pointer-events: none; user-select: none">
      @if (who()) {
        <svg:tspan [attr.x]="m().anchor.x + 10 / scale()" [attr.fill]="color()">{{ who() }}</svg:tspan>
      }
      @for (line of m().lines; track $index) {
        <svg:tspan [attr.x]="m().anchor.x + 10 / scale()" [attr.dy]="$first && !who() ? 0 : '1.3em'">{{ line }}</svg:tspan>
      }
    </svg:text>
  `,
})
export class MeasureFigure {
  m = input.required<Measurement>();
  start = input.required<Point>();
  end = input.required<Point>();
  /** Escala da câmera. */
  scale = input<number>(1);
  color = input<string>('#4dd0ff');
  /** Nome de quem mede (somente para réguas de outros usuários). */
  who = input<string>('');

  points(): string {
    return this.m().polygon.map((p) => `${p.x},${p.y}`).join(' ');
  }
}
