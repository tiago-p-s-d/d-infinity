import { Component, input, output, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MapToken } from '../../../../../interfaces/map-token.model';

@Component({
  selector: 'app-game-objects',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './game-objects.html',
  styleUrl: './game-objects.scss',
})
export class GameObjects {
  tokens = input<MapToken[]>([]);
  currentUserId = input<number>(0);
  isDm = input<boolean>(false);
  cellSize = input<number>(50);
  /** Deslocamento do grid em pixels da imagem; o encaixe dos tokens respeita a mesma calibragem. */
  offsetX = input<number>(0);
  offsetY = input<number>(0);
  /** Escala atual da câmera, para converter o movimento do mouse em pixels do mapa. */
  zoom = input<number>(1.0);
  /** Com uma ferramenta de régua/desenho ativa os tokens não capturam o mouse. */
  interactive = input<boolean>(true);
  deleteMode = input<boolean>(false);

  tokenMoved = output<{ tokenId: number; coordX: number; coordY: number }>();
  tokenClicked = output<MapToken>();
  tokenDeleteRequested = output<MapToken>();

  // Posição provisória durante o arrasto. Fica em signal para a tela atualizar a cada movimento
  // (e a animação de deslizamento ser desligada só enquanto o usuário segura o token).
  draggingId = signal<number | null>(null);
  private dragPos = signal<{ x: number; y: number }>({ x: 0, y: 0 });

  px(token: MapToken): number {
    return this.cellSize() * (token.size || 1);
  }

  left(token: MapToken): number {
    return this.draggingId() === token.id ? this.dragPos().x : token.coordX;
  }

  top(token: MapToken): number {
    return this.draggingId() === token.id ? this.dragPos().y : token.coordY;
  }

  isOwn(token: MapToken): boolean {
    return this.currentUserId() > 0 && token.ownerUserId === this.currentUserId();
  }

  canMove(token: MapToken): boolean {
    return this.interactive() && !this.deleteMode() && (this.isDm() || this.isOwn(token));
  }

  onTokenClick(event: MouseEvent, token: MapToken): void {
    if (!this.deleteMode() || !this.isDm()) return;
    event.stopPropagation();
    event.preventDefault();
    this.tokenDeleteRequested.emit(token);
  }

  onTokenDblClick(event: MouseEvent, token: MapToken): void {
    if (this.deleteMode()) return;
    event.stopPropagation();
    event.preventDefault();
    this.tokenClicked.emit(token);
  }

  onMouseDown(event: MouseEvent, token: MapToken): void {
    if (event.button !== 0 || !this.canMove(token)) return;

    event.stopPropagation();

    const startX = event.clientX;
    const startY = event.clientY;
    const initialX = token.coordX;
    const initialY = token.coordY;
    const scale = Math.max(0.1, this.zoom());

    let current = { x: initialX, y: initialY };
    let hasMoved = false;

    const onMouseMove = (moveEvent: MouseEvent) => {
      const dx = (moveEvent.clientX - startX) / scale;
      const dy = (moveEvent.clientY - startY) / scale;
      // Pequena zona morta: um clique (ou duplo clique) não deve contar como movimento.
      if (!hasMoved && Math.hypot(dx, dy) < 3 / scale) return;

      hasMoved = true;
      current = { x: Math.max(0, initialX + dx), y: Math.max(0, initialY + dy) };
      this.draggingId.set(token.id);
      this.dragPos.set(current);
    };

    const onMouseUp = () => {
      window.removeEventListener('mousemove', onMouseMove);
      window.removeEventListener('mouseup', onMouseUp);

      if (hasMoved) {
        const snapped = this.snapToGrid(current.x, current.y);
        this.tokenMoved.emit({ tokenId: token.id, coordX: snapped.x, coordY: snapped.y });
      }
      // O token desliza do ponto solto até a célula, pois a transição volta a valer.
      this.draggingId.set(null);
    };

    window.addEventListener('mousemove', onMouseMove);
    window.addEventListener('mouseup', onMouseUp);
  }

  private snapToGrid(x: number, y: number): { x: number; y: number } {
    const size = this.cellSize();
    if (size <= 0) return { x: Math.round(x), y: Math.round(y) };

    const ox = this.offsetX();
    const oy = this.offsetY();
    return {
      x: Math.max(0, ox + Math.round((x - ox) / size) * size),
      y: Math.max(0, oy + Math.round((y - oy) / size) * size),
    };
  }
}
