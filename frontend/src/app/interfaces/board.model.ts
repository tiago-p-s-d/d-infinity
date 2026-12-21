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
}

export interface BoardState {
  enabled: boolean;
  visionRadius: number;
  mapId: number | null;
  obstacles: MapObstacle[];
  grid: GridSettings | null;
}

/** Ferramenta ativa do menu Tools do DM. */
export type BoardTool = 'none' | 'wall' | 'door' | 'window';
