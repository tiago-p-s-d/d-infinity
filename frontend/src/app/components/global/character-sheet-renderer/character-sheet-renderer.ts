import { Component, EventEmitter, HostListener, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

export interface SheetCompendium {
  classes: { id: number; name: string }[];
  races: { id: number; name: string }[];
  spells: { id: number; name: string }[];
  skills: { id: number; name: string }[];
  items: { id: number; name: string }[];
}

@Component({
  selector: 'app-character-sheet-renderer',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './character-sheet-renderer.html',
  styleUrl: './character-sheet-renderer.scss',
})
export class CharacterSheetRenderer {
  @Input() modelName: string = '';
  @Input() isGlobal: boolean = false;
  @Input() characterName: string = '';
  @Input() definitions: any[] = [];
  @Input() values: Record<string, any> = {};
  @Input() readonly: boolean = false;
  @Input() editLayoutMode: boolean = false;
  @Input() compendium: SheetCompendium = {
    classes: [],
    races: [],
    spells: [],
    skills: [],
    items: [],
  };

  @Output() valuesChange = new EventEmitter<Record<string, any>>();
  @Output() definitionsChange = new EventEmitter<any[]>();

  selectedPageIndex = 0;

  // Drag-and-drop reorder state
  draggedFieldKey: string | null = null;
  dragOverFieldKey: string | null = null;

  // Edge resize state
  private resizingField: any = null;
  private resizeAxis: 'x' | 'y' | 'xy' = 'x';
  private resizeStartX = 0;
  private resizeStartY = 0;
  private resizeStartColSpan = 4;
  private resizeStartRowSpan = 1;
  private resizeColWidth = 80;

  get sheetTheme(): string {
    for (const d of this.definitions || []) {
      if (d?.layout?.theme) return d.layout.theme;
    }
    return 'dark';
  }

  get pages(): string[] {
    const pageSet: string[] = [];
    for (const raw of this.definitions || []) {
      const page = raw?.layout?.page?.trim() || 'Main';
      if (!pageSet.includes(page)) {
        pageSet.push(page);
      }
    }
    return pageSet.length > 0 ? pageSet : ['Main'];
  }

  get activePage(): string {
    const list = this.pages;
    if (this.selectedPageIndex >= list.length) {
      this.selectedPageIndex = 0;
    }
    return list[this.selectedPageIndex] || 'Main';
  }

  get hasMultiColumnLayout(): boolean {
    const currentPage = this.activePage;
    return (this.definitions || []).some(
      d => (d?.layout?.page?.trim() || 'Main') === currentPage && [1, 2, 3].includes(Number(d?.layout?.column))
    );
  }

  getSectionsForColumn(column: number): { title: string; fields: any[] }[] {
    const currentPage = this.activePage;
    const map = new Map<string, any[]>();
    for (const raw of this.definitions || []) {
      const page = raw?.layout?.page?.trim() || 'Main';
      if (page !== currentPage) continue;

      const col = Number(raw?.layout?.column ?? 0);
      if (col !== column) continue;

      const section = raw?.layout?.section?.trim() || 'General';
      if (!map.has(section)) {
        map.set(section, []);
      }
      map.get(section)!.push(raw);
    }
    return Array.from(map.entries()).map(([title, fields]) => ({ title, fields }));
  }

  getCheckRowMod(opt: any): string {
    const abilityKey = opt?.ability || 'strength';
    const score = Number(this.values[abilityKey] ?? 10);
    const base = Number.isNaN(score) ? 0 : Math.floor((score - 10) / 2);
    const prof = this.values[`${opt.key}_prof`] ? Number(this.values['proficiency_bonus'] ?? 2) : 0;
    const total = base + prof;
    return total >= 0 ? `+${total}` : `${total}`;
  }

  getFieldKey(field: any): string {
    return field.key || field.name || '';
  }

  getFieldVariant(field: any): string {
    return field?.layout?.variant || 'default';
  }

  getColSpan(field: any): number {
    const span = Number(field?.layout?.colSpan);
    if (span >= 1 && span <= 12) return span;
    if (field?.type === 'textarea' || field?.type === 'entity_reference') return 12;
    return 4;
  }

  getRowSpan(field: any): number {
    const span = Number(field?.layout?.rowSpan);
    if (span >= 1 && span <= 4) return span;
    return field?.type === 'textarea' ? 2 : 1;
  }

  getAbilityMod(key: string): string {
    const score = Number(this.values[key] ?? 10);
    if (Number.isNaN(score)) return '+0';
    const mod = Math.floor((score - 10) / 2);
    return mod >= 0 ? `+${mod}` : `${mod}`;
  }

  // Compendium helpers (Select by Name -> Save ID)
  getCompendiumItems(dataSource?: string): { id: number; name: string }[] {
    switch (dataSource) {
      case 'classes': return this.compendium?.classes || [];
      case 'races': return this.compendium?.races || [];
      case 'spells': return this.compendium?.spells || [];
      case 'skills': return this.compendium?.skills || [];
      case 'inventory_items': return this.compendium?.items || [];
      default: return [];
    }
  }

  getCompendiumItemName(dataSource: string | undefined, id: any): string {
    const numId = Number(id);
    const found = this.getCompendiumItems(dataSource).find(i => i.id === numId);
    return found ? found.name : `#${id}`;
  }

  getArrayValue(key: string): number[] {
    const val = this.values[key];
    if (Array.isArray(val)) return val.map(Number);
    if (typeof val === 'string' && val.trim().startsWith('[')) {
      try {
        const parsed = JSON.parse(val);
        return Array.isArray(parsed) ? parsed.map(Number) : [];
      } catch {
        return [];
      }
    }
    return [];
  }

  addToCompendiumArray(key: string, event: Event): void {
    const select = event.target as HTMLSelectElement;
    const id = Number(select.value);
    if (!id) return;
    const current = this.getArrayValue(key);
    if (!current.includes(id)) {
      this.values[key] = [...current, id];
      this.onValueChange();
    }
    select.value = '';
  }

  removeFromCompendiumArray(key: string, id: number): void {
    const current = this.getArrayValue(key);
    this.values[key] = current.filter(x => x !== id);
    this.onValueChange();
  }

  onValueChange(): void {
    this.valuesChange.emit({ ...this.values });
  }

  // Drag-and-Drop Reorder
  onDragStart(event: DragEvent, field: any): void {
    if (!this.editLayoutMode || this.resizingField) {
      event.preventDefault();
      return;
    }
    this.draggedFieldKey = this.getFieldKey(field);
    if (event.dataTransfer) {
      event.dataTransfer.effectAllowed = 'move';
      event.dataTransfer.setData('text/plain', this.draggedFieldKey);
    }
  }

  onDragOver(event: DragEvent, targetField: any): void {
    if (!this.editLayoutMode || !this.draggedFieldKey) return;
    event.preventDefault();
    this.dragOverFieldKey = this.getFieldKey(targetField);
  }

  onDrop(event: DragEvent, targetField: any): void {
    if (!this.editLayoutMode || !this.draggedFieldKey) return;
    event.preventDefault();
    const targetKey = this.getFieldKey(targetField);
    if (this.draggedFieldKey === targetKey) {
      this.onDragEnd();
      return;
    }

    const updated = [...this.definitions];
    const fromIdx = updated.findIndex(f => this.getFieldKey(f) === this.draggedFieldKey);
    const toIdx = updated.findIndex(f => this.getFieldKey(f) === targetKey);
    if (fromIdx === -1 || toIdx === -1) {
      this.onDragEnd();
      return;
    }

    const [moved] = updated.splice(fromIdx, 1);
    const targetSection = targetField.layout?.section || 'General';
    const targetPage = targetField.layout?.page || 'Main';
    moved.layout = { ...(moved.layout || {}), section: targetSection, page: targetPage };
    updated.splice(toIdx, 0, moved);

    this.definitions = updated;
    this.definitionsChange.emit(updated);
    this.onDragEnd();
  }

  onDragEnd(): void {
    this.draggedFieldKey = null;
    this.dragOverFieldKey = null;
  }

  // Edge Resize
  startResize(event: PointerEvent, field: any, axis: 'x' | 'y' | 'xy'): void {
    if (!this.editLayoutMode) return;
    event.preventDefault();
    event.stopPropagation();

    const cellEl = (event.target as HTMLElement).closest('.db-grid-cell') as HTMLElement | null;
    const gridEl = cellEl?.closest('.db-grid-12') as HTMLElement | null;
    const gridWidth = gridEl ? gridEl.getBoundingClientRect().width : 960;

    this.resizingField = field;
    this.resizeAxis = axis;
    this.resizeStartX = event.clientX;
    this.resizeStartY = event.clientY;
    this.resizeStartColSpan = this.getColSpan(field);
    this.resizeStartRowSpan = this.getRowSpan(field);
    this.resizeColWidth = Math.max(24, gridWidth / 12);
  }

  @HostListener('window:pointermove', ['$event'])
  onPointerMove(event: PointerEvent): void {
    if (!this.resizingField) return;
    const layout = { ...(this.resizingField.layout || {}) };

    if (this.resizeAxis === 'x' || this.resizeAxis === 'xy') {
      const deltaCols = Math.round((event.clientX - this.resizeStartX) / this.resizeColWidth);
      layout.colSpan = Math.min(12, Math.max(1, this.resizeStartColSpan + deltaCols));
    }

    if (this.resizeAxis === 'y' || this.resizeAxis === 'xy') {
      const deltaRows = Math.round((event.clientY - this.resizeStartY) / 70);
      layout.rowSpan = Math.min(4, Math.max(1, this.resizeStartRowSpan + deltaRows));
    }

    this.resizingField.layout = layout;
  }

  @HostListener('window:pointerup')
  onPointerUp(): void {
    if (!this.resizingField) return;
    this.resizingField = null;
    this.definitionsChange.emit([...this.definitions]);
  }
}
