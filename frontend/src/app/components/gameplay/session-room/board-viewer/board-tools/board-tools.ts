import { Component, computed, effect, inject, input, output, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { BoardTool, ObstacleKind, SCALE_UNITS } from '../../../../../interfaces/board.model';
import { BoardService } from '../../../../../services/gameplay/board/board-service';
import { MapTokenService } from '../../../../../services/gameplay/token/map-token-service';

type ToolsTab = 'fog' | 'grid';

/** Menu "Tools" do DM: fog of war, objetos que bloqueiam visão e calibragem do grid. */
@Component({
  selector: 'app-board-tools',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './board-tools.html',
  styleUrl: './board-tools.scss',
})
export class BoardTools {
  campaignId = input.required<number>();
  /** Mensagem de erro vinda de ações feitas no tabuleiro (ex.: desenhar objeto). */
  error = input<string>('');
  closed = output<void>();

  board = inject(BoardService);
  private tokenService = inject(MapTokenService);

  tab = signal<ToolsTab>('fog');
  localError = signal('');
  message = computed(() => this.localError() || this.error());

  // Rascunho do grid: só é enviado ao servidor ao soltar o controle (evento `change`).
  gridSize = signal(70);
  gridOffsetX = signal(0);
  gridOffsetY = signal(0);

  gridScale = signal(1.5);
  gridUnit = signal('m');
  readonly units = SCALE_UNITS;

  radiusDraft = signal(6);

  readonly drawTools: { id: BoardTool; label: string; icon: string }[] = [
    { id: 'wall', label: 'Wall', icon: '▬' },
    { id: 'door', label: 'Door', icon: '🚪' },
    { id: 'window', label: 'Window', icon: '🪟' },
  ];

  constructor() {
    effect(() => {
      const grid = this.board.grid();
      if (grid) {
        this.gridSize.set(grid.cellSize);
        this.gridOffsetX.set(grid.offsetX);
        this.gridOffsetY.set(grid.offsetY);
        this.gridScale.set(grid.scalePerCell);
        this.gridUnit.set(grid.scaleUnit);
      }
    });
    effect(() => this.radiusDraft.set(this.board.visionRadius()));
  }

  // ---- Fog ----

  toggleFog(enabled: boolean): void {
    this.board
      .updateFog(this.campaignId(), enabled, this.board.visionRadius())
      .subscribe({ error: (e) => this.fail(e, 'Could not update fog of war.') });
  }

  saveRadius(): void {
    const radius = Math.min(100, Math.max(0.5, Number(this.radiusDraft()) || 6));
    this.board
      .updateFog(this.campaignId(), this.board.fogEnabled(), radius)
      .subscribe({ error: (e) => this.fail(e, 'Could not update the vision radius.') });
  }

  selectTool(tool: BoardTool): void {
    const next = this.board.activeTool() === tool ? 'none' : tool;
    this.board.activeTool.set(next);
    if (next !== 'none') this.board.measureMode.set('off');
  }

  undoDeleteToken(): void {
    const stack = this.board.deletedTokensStack();
    if (stack.length === 0) return;

    const last = stack[stack.length - 1];
    this.board.deletedTokensStack.set(stack.slice(0, -1));

    this.tokenService.createToken({
      campaignId: this.campaignId(),
      mapId: last.mapId,
      name: last.name,
      tokenImage: last.tokenImage,
      characterSheetId: last.characterSheetId ?? undefined,
      ownerUserId: last.ownerUserId ?? undefined,
      coordX: last.coordX,
      coordY: last.coordY,
      size: last.size || 1,
    }).subscribe({
      error: (e) => this.fail(e, 'Could not restore deleted token.'),
    });
  }

  toggleSelectedBlocksVision(): void {
    const selected = this.board.selectedObstacle();
    if (!selected) return;
    this.board
      .updateObstacle(this.campaignId(), selected.id, { blocksVision: !selected.blocksVision })
      .subscribe({ error: (e) => this.fail(e, 'Could not update the object.') });
  }

  changeSelectedKind(kind: ObstacleKind): void {
    const selected = this.board.selectedObstacle();
    if (!selected || selected.kind === kind) return;
    this.board
      .updateObstacle(this.campaignId(), selected.id, { kind })
      .subscribe({ error: (e) => this.fail(e, 'Could not update the object.') });
  }

  deleteSelected(): void {
    const selected = this.board.selectedObstacle();
    if (!selected) return;
    this.board
      .deleteObstacle(this.campaignId(), selected.id)
      .subscribe({ error: (e) => this.fail(e, 'Could not delete the object.') });
  }

  // ---- Grid ----

  saveGrid(): void {
    this.board
      .saveGrid(this.campaignId(), {
        cellSize: Math.round(Math.min(400, Math.max(10, Number(this.gridSize()) || 70))),
        offsetX: Math.round(Number(this.gridOffsetX()) || 0),
        offsetY: Math.round(Number(this.gridOffsetY()) || 0),
        scalePerCell: Math.min(100000, Math.max(0.01, Number(this.gridScale()) || 1.5)),
        scaleUnit: this.gridUnit(),
      })
      .subscribe({ error: (e) => this.fail(e, 'Could not save the grid.') });
  }

  private fail(err: { error?: { message?: string } }, fallback: string): void {
    this.localError.set(err.error?.message ?? fallback);
    setTimeout(() => this.localError.set(''), 4000);
  }
}
