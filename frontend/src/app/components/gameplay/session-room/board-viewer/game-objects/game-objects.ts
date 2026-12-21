import { Component, input, output } from '@angular/core';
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
  zoom = input<number>(1.0); //modificado

  tokenMoved = output<{ tokenId: number; coordX: number; coordY: number }>();
  tokenClicked = output<MapToken>(); //modificado

  canMove(token: MapToken): boolean {
    return this.isDm() || (token.ownerUserId === this.currentUserId() && this.currentUserId() > 0);
  }

  onTokenDblClick(event: MouseEvent, token: MapToken): void { //modificado
    event.stopPropagation(); //modificado
    event.preventDefault(); //modificado
    console.log('DEBUG: Double click disparado no token:', token); //modificado
    this.tokenClicked.emit(token); //modificado
  } //modificado

  onMouseDown(event: MouseEvent, token: MapToken): void {
    if (event.button !== 0 || !this.canMove(token)) return;

    event.stopPropagation(); //modificado

    const startX = event.clientX;
    const startY = event.clientY;
    const initialCoordX = token.coordX; //modificado
    const initialCoordY = token.coordY; //modificado
    const currentZoom = Math.max(0.1, this.zoom()); //modificado

    let currentX = initialCoordX;
    let currentY = initialCoordY;
    let hasMoved = false; //modificado

    const onMouseMove = (moveEvent: MouseEvent) => {
      hasMoved = true; //modificado
      const deltaX = (moveEvent.clientX - startX) / currentZoom; //modificado
      const deltaY = (moveEvent.clientY - startY) / currentZoom; //modificado

      currentX = Math.max(0, Math.round(initialCoordX + deltaX)); //modificado
      currentY = Math.max(0, Math.round(initialCoordY + deltaY)); //modificado

      token.coordX = currentX;
      token.coordY = currentY;
    };

    const onMouseUp = () => {
      window.removeEventListener('mousemove', onMouseMove);
      window.removeEventListener('mouseup', onMouseUp);

      if (hasMoved) { //modificado
        const snapped = this.snapToGrid(currentX, currentY); //modificado
        token.coordX = snapped.x; //modificado
        token.coordY = snapped.y; //modificado

        this.tokenMoved.emit({ //modificado
          tokenId: token.id, //modificado
          coordX: snapped.x, //modificado
          coordY: snapped.y, //modificado
        }); //modificado
      } //modificado
    };

    window.addEventListener('mousemove', onMouseMove);
    window.addEventListener('mouseup', onMouseUp);
  }

  private snapToGrid(x: number, y: number): { x: number; y: number } {
    const size = this.cellSize();
    if (size <= 0) return { x, y };

    return { //modificado
      x: Math.round(x / size) * size, //modificado
      y: Math.round(y / size) * size, //modificado
    }; //modificado
  }
}