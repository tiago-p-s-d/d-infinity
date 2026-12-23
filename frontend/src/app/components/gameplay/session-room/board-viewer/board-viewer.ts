import {
  Component,
  ElementRef,
  HostListener,
  computed,
  effect,
  inject,
  input,
  output,
  signal,
  untracked,
  viewChild,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { CampaignMap } from '../../../../interfaces/map.model';
import { MapToken } from '../../../../interfaces/map-token.model';
import { MapObstacle, MeasureMode, ObstacleKind } from '../../../../interfaces/board.model';
import { GameObjects } from './game-objects/game-objects';
import { BoardTools } from './board-tools/board-tools';
import { MeasureFigure } from './measure-figure/measure-figure';
import { MapTokenService } from '../../../../services/gameplay/token/map-token-service';
import { MapService } from '../../../../services/gameplay/maps/map-service';
import { ChatService } from '../../../../services/gameplay/chat/chat-service';
import { BoardService } from '../../../../services/gameplay/board/board-service';
import { Measurement, measure } from '../../../../utils/measure';
import {
  Point,
  pointInPolygon,
  polygonToSvgPoints,
  visibilityPolygon,
} from '../../../../utils/visibility';

const MIN_SCALE = 0.1;
const MAX_SCALE = 10;

@Component({
  selector: 'app-board-viewer',
  standalone: true,
  imports: [CommonModule, FormsModule, GameObjects, BoardTools, MeasureFigure],
  templateUrl: './board-viewer.html',
  styleUrl: './board-viewer.scss',
})
export class BoardViewer {
  campaignId = input<number>(0);
  currentMapUrl = input<string>('');
  currentMapId = input<number>(0);
  currentUserId = input<number>(0);
  currentCharacterSheetId = input<number>(0);
  isDm = input<boolean>(false);
  /** Tamanho da célula vindo do estado da sala; vale até o servidor enviar a calibragem salva do mapa. */
  gridCellSize = input<number>(70);

  mapChanged = output<string>();
  mapSelected = output<CampaignMap>();
  tokenMovedSignalR = output<{ tokenId: number; coordX: number; coordY: number }>();
  openCharacterSheet = output<number>();

  public tokenService = inject(MapTokenService);
  public board = inject(BoardService);
  private mapService = inject(MapService);
  private chat = inject(ChatService);

  private viewport = viewChild<ElementRef<HTMLElement>>('viewport');

  // ---- Câmera (local a cada usuário): zoom com a roda e arrastar para mover ----
  scale = signal(1);
  panX = signal(0);
  panY = signal(0);
  isPanning = signal(false);
  mapWidth = signal(0);
  mapHeight = signal(0);

  stageTransform = computed(
    () => `translate(${this.panX()}px, ${this.panY()}px) scale(${this.scale()})`
  );

  // ---- Grid ----
  cellSize = computed(() => this.board.grid()?.cellSize ?? this.gridCellSize());
  gridOffsetX = computed(() => this.board.grid()?.offsetX ?? 0);
  gridOffsetY = computed(() => this.board.grid()?.offsetY ?? 0);

  // ---- UI ----
  availableMaps = signal<CampaignMap[]>([]);
  loadingMaps = signal<boolean>(false);
  showMapModal = signal<boolean>(false);
  showTokenModal = signal<boolean>(false);
  showTools = signal<boolean>(false);

  newMapInput = '';
  newTokenName = '';
  newTokenImage = '';

  // ---- Desenho de objetos (DM) ----
  drawStart = signal<Point | null>(null);
  drawCursor = signal<Point | null>(null);
  toolError = signal<string>('');

  // ---- Régua (todos os usuários; as medidas são locais) ----
  measureStart = signal<Point | null>(null);
  measureEnd = signal<Point | null>(null);

  measurement = computed<Measurement | null>(() => {
    const mode = this.board.measureMode();
    const a = this.measureStart();
    const b = this.measureEnd();
    if (mode === 'off' || !a || !b) return null;

    const grid = this.board.grid();
    return measure(mode, a, b, {
      cellPx: this.cellSize(),
      perCell: grid?.scalePerCell ?? 1.5,
      unit: grid?.scaleUnit ?? 'm',
    });
  });

  /** Réguas dos outros usuários, já convertidas para a escala do mapa. */
  remoteMeasurements = computed(() => {
    const grid = this.board.grid();
    const scale = { cellPx: this.cellSize(), perCell: grid?.scalePerCell ?? 1.5, unit: grid?.scaleUnit ?? 'm' };
    return this.board.remoteMeasures().map((r) => {
      const start = { x: r.x1, y: r.y1 };
      const end = { x: r.x2, y: r.y2 };
      return {
        userId: r.userId,
        userName: r.userName,
        start,
        end,
        measurement: measure(r.mode, start, end, scale),
        // Uma cor estável por usuário para distinguir quem está medindo
        color: `hsl(${(r.userId * 67) % 360} 85% 65%)`,
      };
    });
  });

  readonly measureModes: { id: Exclude<MeasureMode, 'off'>; icon: string; label: string }[] = [
    { id: 'ruler', icon: '📏', label: 'Ruler' },
    { id: 'circle', icon: '◯', label: 'Circle (radius, diameter, area)' },
    { id: 'square', icon: '▢', label: 'Rectangle (sides, area, perimeter)' },
    { id: 'cone', icon: '◣', label: 'Cone (length, area, perimeter)' },
  ];

  // ---- Fog of war ----
  /** O DM vê tudo, exceto quando liga a prévia "ver como jogador". */
  viewingAsPlayer = computed(() => !this.isDm() || this.board.previewAsPlayer());
  fogActive = computed(() => this.board.fogEnabled());

  private isVisionSource = (t: MapToken) => !t.ownerIsDm && t.ownerUserId != null;

  private visionPolygons = computed<Point[][]>(() => {
    if (!this.fogActive()) return [];
    const cell = this.cellSize();
    const radius = this.board.visionRadius() * cell;
    const blockers = this.board.obstacles().filter((o) => o.blocksVision);

    return this.tokenService
      .tokens()
      .filter(this.isVisionSource)
      .map((t) => {
        const half = (cell * (t.size || 1)) / 2;
        return visibilityPolygon({ x: t.coordX + half, y: t.coordY + half }, radius, blockers);
      });
  });

  fogPolygonPoints = computed(() => this.visionPolygons().map(polygonToSvgPoints));
  fogOpacity = computed(() => (this.viewingAsPlayer() ? 1 : 0.45));
  fogBlur = computed(() => Math.max(2, this.cellSize() * 0.12));

  /** Tokens que o usuário pode ver: com fog ativo, jogadores só enxergam o que está no raio de visão. */
  visibleTokens = computed<MapToken[]>(() => {
    const tokens = this.tokenService.tokens();
    if (!this.fogActive() || !this.viewingAsPlayer()) return tokens;

    const polygons = this.visionPolygons();
    const cell = this.cellSize();
    return tokens.filter((t) => {
      if (this.isVisionSource(t)) return true;
      const half = (cell * (t.size || 1)) / 2;
      const center = { x: t.coordX + half, y: t.coordY + half };
      return polygons.some((p) => pointInPolygon(center, p));
    });
  });

  canCreateToken = computed(() => {
    const hasMap = this.currentMapId() > 0 || Boolean(this.currentMapUrl());
    const isDmUser = this.isDm();
    const userId = this.currentUserId();

    if (!hasMap) return false;
    if (isDmUser) return true;
    if (userId <= 0) return false;

    const alreadyHasToken = this.tokenService.tokens().some((t) => t.ownerUserId === userId);
    return !alreadyHasToken;
  });

  constructor() {
    // Trocar de figura (ou desligar a régua) apaga a medição anterior.
    effect(() => {
      this.board.measureMode();
      untracked(() => this.clearMeasure());
    });

    // Compartilha a minha régua com a sala enquanto eu meço (no máximo ~20 envios por segundo).
    effect(() => {
      const mode = this.board.measureMode();
      const a = this.measureStart();
      const b = this.measureEnd();
      untracked(() => this.pushMeasure(mode, a, b));
    });

    // Ao trocar de mapa (ou entrar na sala): carrega tokens e o estado do tabuleiro do mapa ativo.
    effect(() => {
      const mapId = this.currentMapId();
      const campaignId = this.campaignId();
      if (mapId <= 0 || campaignId <= 0) return;

      untracked(() => {
        this.tokenService.loadTokensByMap(mapId, campaignId).subscribe({
          error: (err) => console.error('Error loading tokens for map:', err),
        });
        this.board.load(campaignId).subscribe({
          error: (err) => console.error('Error loading board state:', err),
        });
      });
    });
  }

  // ======================= Câmera =======================

  onMapLoaded(event: Event): void {
    const img = event.target as HTMLImageElement;
    this.mapWidth.set(img.naturalWidth);
    this.mapHeight.set(img.naturalHeight);
    this.fitToView();
  }

  fitToView(): void {
    const vp = this.viewport()?.nativeElement;
    const w = this.mapWidth();
    const h = this.mapHeight();
    if (!vp || !w || !h) return;

    const fit = Math.min(vp.clientWidth / w, vp.clientHeight / h) * 0.95;
    const scale = Math.min(MAX_SCALE, Math.max(MIN_SCALE, fit));
    this.scale.set(scale);
    this.panX.set((vp.clientWidth - w * scale) / 2);
    this.panY.set((vp.clientHeight - h * scale) / 2);
  }

  onWheel(event: WheelEvent): void {
    event.preventDefault();
    const vp = this.viewport()?.nativeElement;
    if (!vp) return;

    const rect = vp.getBoundingClientRect();
    // deltaMode 1 = linhas (mouses com roda "clicada"); normaliza para pixels
    const delta = event.deltaMode === 1 ? event.deltaY * 33 : event.deltaY;
    this.zoomAt(event.clientX - rect.left, event.clientY - rect.top, this.scale() * Math.exp(-delta * 0.0015));
  }

  /** Muda o zoom mantendo o ponto (cx, cy) do viewport parado sob o cursor. */
  private zoomAt(cx: number, cy: number, nextScale: number): void {
    const next = Math.min(MAX_SCALE, Math.max(MIN_SCALE, nextScale));
    const ratio = next / this.scale();
    this.panX.set(cx - (cx - this.panX()) * ratio);
    this.panY.set(cy - (cy - this.panY()) * ratio);
    this.scale.set(next);
  }

  zoomIn(): void {
    this.zoomFromCenter(1.2);
  }

  zoomOut(): void {
    this.zoomFromCenter(1 / 1.2);
  }

  private zoomFromCenter(factor: number): void {
    const vp = this.viewport()?.nativeElement;
    if (!vp) return;
    this.zoomAt(vp.clientWidth / 2, vp.clientHeight / 2, this.scale() * factor);
  }

  onViewportMouseDown(event: MouseEvent): void {
    const target = event.target as HTMLElement | null;
    if (target?.closest('.modal-overlay, .board-hud, .tools-panel')) return;

    const panWithLeft =
      event.button === 0 && this.board.activeTool() === 'none' && this.board.measureMode() === 'off';
    if (!panWithLeft && event.button !== 1) return;

    event.preventDefault();
    const startX = event.clientX;
    const startY = event.clientY;
    const originX = this.panX();
    const originY = this.panY();
    this.isPanning.set(true);

    const onMove = (e: MouseEvent) => {
      this.panX.set(originX + e.clientX - startX);
      this.panY.set(originY + e.clientY - startY);
    };
    const onUp = () => {
      this.isPanning.set(false);
      window.removeEventListener('mousemove', onMove);
      window.removeEventListener('mouseup', onUp);
    };
    window.addEventListener('mousemove', onMove);
    window.addEventListener('mouseup', onUp);
  }

  /** Converte coordenadas da tela em pixels da imagem do mapa. */
  private toMapPoint(event: MouseEvent): Point {
    const rect = this.viewport()!.nativeElement.getBoundingClientRect();
    return {
      x: (event.clientX - rect.left - this.panX()) / this.scale(),
      y: (event.clientY - rect.top - this.panY()) / this.scale(),
    };
  }

  /** `toCenter`: encaixa no centro da célula (régua); senão, nos cantos do grid (objetos do DM). */
  private snapPoint(p: Point, event: MouseEvent, enabled = this.board.snapToGrid(), toCenter = false): Point {
    if (!enabled || event.altKey) return { x: Math.round(p.x), y: Math.round(p.y) };
    const cell = this.cellSize();
    const ox = this.gridOffsetX();
    const oy = this.gridOffsetY();
    if (toCenter) {
      return {
        x: ox + (Math.floor((p.x - ox) / cell) + 0.5) * cell,
        y: oy + (Math.floor((p.y - oy) / cell) + 0.5) * cell,
      };
    }
    return {
      x: ox + Math.round((p.x - ox) / cell) * cell,
      y: oy + Math.round((p.y - oy) / cell) * cell,
    };
  }

  // ======================= Régua =======================

  toggleMeasure(mode: Exclude<MeasureMode, 'off'>): void {
    const next = this.board.measureMode() === mode ? 'off' : mode;
    this.board.measureMode.set(next);
    if (next !== 'off') {
      this.board.activeTool.set('none');
      this.cancelDrawing();
    }
  }

  private sharing = false;
  private lastShared = 0;
  private trailing?: ReturnType<typeof setTimeout>;

  private pushMeasure(mode: MeasureMode, a: Point | null, b: Point | null): void {
    clearTimeout(this.trailing);
    const campaignId = this.campaignId();
    if (campaignId <= 0) return;

    if (mode === 'off' || !a || !b) {
      if (this.sharing) {
        this.sharing = false;
        this.chat.clearMeasure(campaignId);
      }
      return;
    }

    const send = () => {
      this.sharing = true;
      this.lastShared = Date.now();
      this.chat.shareMeasure(campaignId, { mode, x1: a.x, y1: a.y, x2: b.x, y2: b.y });
    };
    const wait = 50 - (Date.now() - this.lastShared);
    if (wait <= 0) send();
    else this.trailing = setTimeout(send, wait); // garante que a posição final sempre seja enviada
  }

  clearMeasure(): void {
    this.measureStart.set(null);
    this.measureEnd.set(null);
  }

  onMeasureMouseDown(event: MouseEvent): void {
    if (event.button !== 0) return; // botão do meio continua movendo a câmera
    event.stopPropagation();
    event.preventDefault();

    const snap = this.board.measureSnap();
    const start = this.snapPoint(this.toMapPoint(event), event, snap, true);
    this.measureStart.set(start);
    this.measureEnd.set(start);

    const onMove = (e: MouseEvent) => this.measureEnd.set(this.snapPoint(this.toMapPoint(e), e, snap, true));
    const onUp = () => {
      window.removeEventListener('mousemove', onMove);
      window.removeEventListener('mouseup', onUp);
      const a = this.measureStart();
      const b = this.measureEnd();
      if (a && b && a.x === b.x && a.y === b.y) this.clearMeasure(); // clique sem arrastar
    };
    window.addEventListener('mousemove', onMove);
    window.addEventListener('mouseup', onUp);
  }

  // ======================= Objetos que bloqueiam visão (DM) =======================

  onToolMouseMove(event: MouseEvent): void {
    if (this.drawStart()) this.drawCursor.set(this.snapPoint(this.toMapPoint(event), event));
  }

  onToolClick(event: MouseEvent): void {
    const tool = this.board.activeTool();
    if (tool === 'none' || tool === 'delete-token' || !this.isDm()) return;

    const point = this.snapPoint(this.toMapPoint(event), event);
    const start = this.drawStart();
    if (!start) {
      this.drawStart.set(point);
      this.drawCursor.set(point);
      return;
    }
    if (start.x === point.x && start.y === point.y) return;

    this.createObstacle(tool, start, point);
    // Continua encadeando: o fim deste segmento é o começo do próximo (Esc ou botão direito termina).
    this.drawStart.set(point);
  }

  cancelDrawing(event?: Event): void {
    event?.preventDefault();
    this.drawStart.set(null);
    this.drawCursor.set(null);
  }

  private createObstacle(kind: ObstacleKind, a: Point, b: Point): void {
    this.board
      .createObstacle(this.campaignId(), {
        kind,
        x1: a.x,
        y1: a.y,
        x2: b.x,
        y2: b.y,
        blocksVision: this.board.newObstacleBlocksVision(),
      })
      .subscribe({
        next: () => this.toolError.set(''),
        error: (err) => this.toolError.set(err.error?.message ?? 'Could not create the object.'),
      });
  }

  selectObstacle(event: MouseEvent, obstacle: MapObstacle): void {
    event.stopPropagation();
    this.board.selectedObstacleId.set(obstacle.id);
  }

  obstacleStroke(o: MapObstacle): string {
    return o.kind === 'door' ? '#d9822b' : o.kind === 'window' ? '#5ec8ff' : '#ffb020';
  }

  @HostListener('window:keydown', ['$event'])
  onKeydown(event: KeyboardEvent): void {
    const target = event.target as HTMLElement | null;
    if (target && ['INPUT', 'TEXTAREA', 'SELECT'].includes(target.tagName)) return;

    if (event.key === 'Escape') {
      // Esc desfaz o que estiver em andamento e, se já não houver nada, sai da ferramenta.
      if (this.measureStart()) this.clearMeasure();
      else if (this.board.measureMode() !== 'off') this.board.measureMode.set('off');
      else if (this.isDm() && this.drawStart()) this.cancelDrawing();
      else if (this.isDm()) this.board.activeTool.set('none');
    } else if (
      this.isDm() &&
      (event.key === 'Delete' || event.key === 'Backspace') &&
      this.board.selectedObstacleId() != null
    ) {
      event.preventDefault();
      this.board.deleteObstacle(this.campaignId(), this.board.selectedObstacleId()!).subscribe({
        error: (err) => this.toolError.set(err.error?.message ?? 'Could not delete the object.'),
      });
    }
  }

  // ======================= Tokens =======================

  onFileSelected(event: Event): void {
    const inputEl = event.target as HTMLInputElement;
    if (inputEl.files && inputEl.files[0]) {
      const file = inputEl.files[0];
      const reader = new FileReader();
      reader.onload = () => {
        this.newTokenImage = reader.result as string;
      };
      reader.readAsDataURL(file);
    }
  }

  createToken(): void {
    const mapId = this.currentMapId();
    const userId = this.currentUserId();
    const sheetId = this.currentCharacterSheetId();

    if (!this.newTokenName.trim() || !this.newTokenImage.trim()) return;
    if (mapId <= 0) {
      alert('Cannot create token: No active map selected.');
      return;
    }

    // Nasce no centro do que o usuário está vendo, alinhado ao grid.
    const vp = this.viewport()?.nativeElement;
    const center = vp
      ? {
          x: (vp.clientWidth / 2 - this.panX()) / this.scale(),
          y: (vp.clientHeight / 2 - this.panY()) / this.scale(),
        }
      : { x: 0, y: 0 };
    const cell = this.cellSize();
    const ox = this.gridOffsetX();
    const oy = this.gridOffsetY();
    const coordX = ox + Math.max(0, Math.round((center.x - ox) / cell)) * cell;
    const coordY = oy + Math.max(0, Math.round((center.y - oy) / cell)) * cell;

    this.tokenService
      .createToken({
        campaignId: this.campaignId(),
        name: this.newTokenName.trim(),
        tokenImage: this.newTokenImage.trim(),
        mapId,
        characterSheetId: sheetId > 0 ? sheetId : null,
        ownerUserId: userId > 0 ? userId : null,
        coordX,
        coordY,
        size: 1.0,
      })
      .subscribe({
        next: () => {
          this.newTokenName = '';
          this.newTokenImage = '';
          this.showTokenModal.set(false);
        },
        error: (err) => {
          const errorDetail = err.error?.message || err.message || 'Unknown error';
          console.error('Error creating token:', errorDetail, err);
          alert(`Failed to create token: ${errorDetail}`);
        },
      });
  }

  onTokenMoved(event: { tokenId: number; coordX: number; coordY: number }): void {
    this.tokenService.updateTokenPositionInMemory(event.tokenId, event.coordX, event.coordY);
    this.tokenMovedSignalR.emit(event);
  }

  onTokenClicked(token: MapToken): void {
    if (token.characterSheetId && token.characterSheetId > 0) {
      this.openCharacterSheet.emit(token.characterSheetId);
    }
  }

  onDeleteToken(token: MapToken): void {
    if (!this.isDm()) return;

    this.tokenService.deleteToken(token.id, this.campaignId()).subscribe({
      next: () => {
        this.board.deletedTokensStack.update((stack) => [...stack, token]);
      },
      error: (err: any) => console.error('Failed to delete token:', err),
    });
  }

  // ======================= Mapas =======================

  openMapSelector(): void {
    if (!this.isDm()) return;
    this.showMapModal.set(true);
    this.fetchSavedMaps();
  }

  fetchSavedMaps(): void {
    this.loadingMaps.set(true);
    this.mapService.getMaps(this.campaignId()).subscribe({
      next: (maps) => {
        this.availableMaps.set(maps);
        this.loadingMaps.set(false);
      },
      error: (err) => {
        console.error('Error fetching maps:', err);
        this.loadingMaps.set(false);
      },
    });
  }

  selectSavedMap(map: CampaignMap): void {
    const cId = this.campaignId();
    this.showMapModal.set(false);

    const announce = () => {
      this.mapChanged.emit(map.mapImage);
      this.mapSelected.emit(map);
    };

    if (cId > 0 && map.id > 0) {
      // Só avisa os jogadores depois de salvar: eles recarregam tokens/fog do mapa ativo no servidor.
      this.mapService.setActiveMap(cId, map.id).subscribe({
        next: announce,
        error: (err) => console.error('Error saving active map to database:', err),
      });
    } else {
      announce();
    }
  }

  applyCustomUrl(): void {
    if (this.newMapInput.trim()) {
      this.mapChanged.emit(this.newMapInput.trim());
      this.newMapInput = '';
      this.showMapModal.set(false);
    }
  }
}
