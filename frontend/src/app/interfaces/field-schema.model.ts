export type FieldType = 
  | 'number' 
  | 'string' 
  | 'boolean' 
  | 'textarea' 
  | 'entity_reference' 
  | 'resource_tracker';

export type EntityDataSource = 
  | 'classes'
  | 'races'
  | 'spells' 
  | 'inventory_items' 
  | 'skills' 
  | 'traits';

export type FieldVariant =
  | 'default'
  | 'ability_box'
  | 'shield'
  | 'stat_badge'
  | 'header_field'
  | 'check_list'
  | 'death_saves'
  | 'coins_strip';

export type SheetTheme =
  | 'dark'
  | 'parchment-crimson'
  | 'parchment-crimson-gold';

export interface FieldLayout {
  page?: string;        // Page/Tab name (e.g. "Page 1 · Core", "Page 2 · Spells")
  column?: number;      // 0 = full-width banner, 1 = left col, 2 = center col, 3 = right col
  section?: string;     // Section/category grouping (e.g. "Attributes", "Combat")
  colSpan?: number;     // 1..12 columns on a 12-col CSS grid
  rowSpan?: number;     // 1..4 rows
  variant?: FieldVariant; // Visual widget style
  theme?: SheetTheme;   // Sheet-level visual theme
}

export interface CheckListOption {
  key: string;
  label: string;
  ability?: string;
  abilityShort?: string;
}

export interface FieldDefinition {
  key: string;                    // Identifier slug (e.g. "known_spells", "equipped_weapons")
  label: string;                  // Display name (e.g. "Known Spells", "Equipped Items")
  type: FieldType;
  value?: any;                    // Default value or direct value (array if isArray is true)
  isArray?: boolean;              // Indicates if the field stores a list (e.g. array of IDs: number[])
  dataSource?: EntityDataSource;  // Compendium target when type === 'entity_reference'
  isTokenBar?: boolean;           // Show as floating bar on board token when type === 'resource_tracker'
  options?: CheckListOption[];    // Options for check_list / coins_strip widgets
  layout?: FieldLayout;           // Visual grid sizing, page, column, variant, and section placement
}
