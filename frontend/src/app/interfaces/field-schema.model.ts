export type FieldType = 
  | 'number' 
  | 'string' 
  | 'boolean' 
  | 'textarea' 
  | 'entity_reference' 
  | 'resource_tracker';

export type EntityDataSource = 
  | 'spells' 
  | 'inventory_items' 
  | 'skills' 
  | 'traits';

export interface FieldDefinition {
  key: string;                    // Identifier slug (e.g. "known_spells", "equipped_weapons")
  label: string;                  // Display name (e.g. "Known Spells", "Equipped Items")
  type: FieldType;
  value?: any;                    // Default value or direct value (array if isArray is true)
  isArray?: boolean;              // Indicates if the field stores a list (e.g. array of IDs: number[])
  dataSource?: EntityDataSource;  // Compendium target when type === 'entity_reference'
  isTokenBar?: boolean;           // Show as floating bar on board token when type === 'resource_tracker'
}