export type ObstacleKind = 'wall' | 'door' | 'window';

/** Segmento posicionado pelo DM, em pixels da imagem do mapa. */
export interface MapObstacle {
  id: number;
  kind: ObstacleKind;
  x1: number;
  y1: number;
  x2: number;
  y2: number;
  /** Quando true, interrompe a linha de visão do fog of war. */
  blocksVision: boolean;
}

export interface GridSettings {
  cellSize: number;
  offsetX: number;
  offsetY: number;
  /** Quanto vale cada célula no mundo do jogo (ex.: 1.5) e a unidade (ex.: "m"). */
  scalePerCell: number;
  scaleUnit: string;
}

/** Figura da régua (acessível a todos). */
export type MeasureMode = 'off' | 'ruler' | 'circle' | 'square' | 'cone';

export const SCALE_UNITS = ['cm', 'm', 'km', 'ft', 'mi'] as const;

export interface BoardState {
  enabled: boolean;
  visionRadius: number;
  mapId: number | null;
  obstacles: MapObstacle[];
  grid: GridSettings | null;
}

/** Ferramenta ativa do menu Tools do DM. */
export type BoardTool = 'none' | 'wall' | 'door' | 'window' | 'delete-token';
