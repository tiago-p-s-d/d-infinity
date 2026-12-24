export interface SheetFieldDefinition {
  name: string;
  type: 'string' | 'number' | 'text' | 'boolean';
}

export interface CharacterSheetModel {
  id: number;
  name: string;
  definitions: SheetFieldDefinition[] | string;
}

export interface CharacterSheetData {
  id: number;
  characterName: string;
  campaignId: number;
  values: Record<string, any> | string;
  model: CharacterSheetModel;
}