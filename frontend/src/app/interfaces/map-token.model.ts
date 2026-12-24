export interface MapToken {
  id: number;
  name: string;
  tokenImage: string;
  coordX: number;
  coordY: number;
  size: number;
  mapId: number;
  characterSheetId: number;
  ownerUserId: number;
  /** True quando o dono é o DM (monstros/NPCs). Tokens de jogadores são as fontes de visão do fog. */
  ownerIsDm?: boolean;
}

export interface CreateMapTokenDto {
  campaignId: number;
  name: string;
  tokenImage: string;
  mapId: number;
  characterSheetId: number | null;
  ownerUserId: number | null;
  coordX?: number;
  coordY?: number;
  size?: number;
}