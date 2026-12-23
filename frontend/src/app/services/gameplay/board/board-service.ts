import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { environment } from '../../../../environments/environment';
import {
  BoardState,
  BoardTool,
  GridSettings,
  MeasureMode,
  MapObstacle,
  ObstacleKind,
} from '../../../interfaces/board.model';
import { MapToken } from '../../../interfaces/map-token.model';

/** Régua de outro usuário, recebida pelo hub. */
export interface RemoteMeasure {
  userId: number;
  userName: string;
  mode: Exclude<MeasureMode, 'off'>;
  x1: number;
  y1: number;
  x2: number;
  y2: number;
}

/** Réguas remotas somem após este tempo sem atualização (caso o outro usuário perca a conexão). */
const REMOTE_MEASURE_TTL_MS = 10_000;

/**
 * Estado do tabuleiro compartilhado na sala: fog of war, objetos que bloqueiam visão e calibragem do grid.
 * A fonte da verdade é o servidor (só o DM escreve); os demais clientes recebem tudo por SignalR.
 * Também guarda o estado de UI das ferramentas do DM (ferramenta ativa, prévia como jogador...).
 */
@Injectable({ providedIn: 'root' })
export class BoardService {
  private http = inject(HttpClient);

  // ---- Estado do servidor ----
  fogEnabled = signal(false);
  visionRadius = signal(6);
  obstacles = signal<MapObstacle[]>([]);
  grid = signal<GridSettings | null>(null);

  // ---- Estado de UI (local) ----
  measureMode = signal<MeasureMode>('off');
  measureSnap = signal(true);
  deletedTokensStack = signal<MapToken[]>([]);
  remoteMeasures = signal<RemoteMeasure[]>([]);
  private remoteTimers = new Map<number, ReturnType<typeof setTimeout>>();

  // Ferramentas abaixo: somente DM
  activeTool = signal<BoardTool>('none');
  previewAsPlayer = signal(false);
  snapToGrid = signal(true);
  showGrid = signal(true);
  newObstacleBlocksVision = signal(true);
  selectedObstacleId = signal<number | null>(null);

  selectedObstacle = computed(
    () => this.obstacles().find((o) => o.id === this.selectedObstacleId()) ?? null
  );

  private url(campaignId: number): string {
    return `${environment.apiUrl}/campaigns/${campaignId}/board`;
  }

  load(campaignId: number): Observable<BoardState> {
    return this.http.get<BoardState>(`${this.url(campaignId)}/fog`).pipe(tap((s) => this.applyState(s)));
  }

  applyState(state: BoardState): void {
    this.fogEnabled.set(state.enabled);
    this.visionRadius.set(state.visionRadius);
    this.obstacles.set(state.obstacles ?? []);
    if (state.grid) this.grid.set(state.grid);
    this.selectedObstacleId.set(null);
  }

  // As escritas abaixo não alteram o estado local: ele chega pelo broadcast do hub (inclusive para o DM),
  // assim todos os clientes passam pelo mesmo caminho e ninguém diverge do que está salvo.

  updateFog(campaignId: number, enabled: boolean, visionRadius: number): Observable<unknown> {
    return this.http.put(`${this.url(campaignId)}/fog`, { enabled, visionRadius });
  }

  createObstacle(
    campaignId: number,
    obstacle: { kind: ObstacleKind; x1: number; y1: number; x2: number; y2: number; blocksVision: boolean }
  ): Observable<unknown> {
    return this.http.post(`${this.url(campaignId)}/obstacles`, obstacle);
  }

  updateObstacle(
    campaignId: number,
    id: number,
    changes: { kind?: ObstacleKind; blocksVision?: boolean }
  ): Observable<unknown> {
    return this.http.put(`${this.url(campaignId)}/obstacles/${id}`, changes);
  }

  deleteObstacle(campaignId: number, id: number): Observable<unknown> {
    return this.http.delete(`${this.url(campaignId)}/obstacles/${id}`);
  }

  saveGrid(campaignId: number, grid: GridSettings): Observable<unknown> {
    return this.http.put(`${this.url(campaignId)}/grid`, grid);
  }

  // ---- Eventos recebidos do hub ----

  onFogSettings(payload: { enabled: boolean; visionRadius: number }): void {
    this.fogEnabled.set(payload.enabled);
    this.visionRadius.set(payload.visionRadius);
  }

  onObstacles(payload: { mapId: number; obstacles: MapObstacle[] }): void {
    this.obstacles.set(payload.obstacles);
    if (!payload.obstacles.some((o) => o.id === this.selectedObstacleId())) {
      this.selectedObstacleId.set(null);
    }
  }

  onGrid(payload: GridSettings): void {
    this.grid.set({
      cellSize: payload.cellSize,
      offsetX: payload.offsetX,
      offsetY: payload.offsetY,
      scalePerCell: payload.scalePerCell,
      scaleUnit: payload.scaleUnit,
    });
  }

  onRemoteMeasure(m: RemoteMeasure): void {
    this.remoteMeasures.update((list) => [...list.filter((r) => r.userId !== m.userId), m]);
    clearTimeout(this.remoteTimers.get(m.userId));
    this.remoteTimers.set(
      m.userId,
      setTimeout(() => this.onRemoteMeasureCleared(m.userId), REMOTE_MEASURE_TTL_MS)
    );
  }

  onRemoteMeasureCleared(userId: number): void {
    clearTimeout(this.remoteTimers.get(userId));
    this.remoteTimers.delete(userId);
    this.remoteMeasures.update((list) => list.filter((r) => r.userId !== userId));
  }
}
