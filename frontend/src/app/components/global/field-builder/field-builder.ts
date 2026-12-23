import { Component, Output, EventEmitter, Input, OnChanges, SimpleChanges } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { FieldDefinition, FieldType } from '../../../interfaces/field-schema.model';

@Component({
  selector: 'app-field-builder',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './field-builder.html',
  styleUrl: './field-builder.scss'
})
export class FieldBuilder implements OnChanges {
  @Input() initialFields: any[] = [];
  @Input() title: string = '';
  @Input() subtitle: string = '';
  @Input() addFieldButtonText: string = 'Add Field';
  @Input() enableLayoutBuilder: boolean = false;

  @Output() onSchemaChange = new EventEmitter<FieldDefinition[]>();

  fields: FieldDefinition[] = [];

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['initialFields'] && changes['initialFields'].currentValue) {
      const source = changes['initialFields'].currentValue;
      this.fields = Array.isArray(source) 
        ? source.map((f: any) => this.normalizeField(f)) 
        : [];
    }
  }

  addField(): void {
    const nextIndex = this.fields.length + 1;
    const defaultLabel = `Field ${nextIndex}`;

    this.fields.push({
      key: this.slugify(defaultLabel),
      label: defaultLabel,
      type: 'string',
      value: '',
      isArray: false,
      isTokenBar: false,
      layout: { colSpan: 4, rowSpan: 1, section: 'General', page: 'Main', variant: 'default' }
    });

    this.emitChanges();
  }

  removeField(index: number): void {
    this.fields.splice(index, 1);
    this.emitChanges();
  }

  moveField(index: number, direction: -1 | 1): void {
    const targetIndex = index + direction;
    if (targetIndex < 0 || targetIndex >= this.fields.length) return;
    const copy = [...this.fields];
    const [moved] = copy.splice(index, 1);
    copy.splice(targetIndex, 0, moved);
    this.fields = copy;
    this.emitChanges();
  }

  onTypeChange(field: FieldDefinition): void {
    if (field.type === 'entity_reference') {
      if (!field.dataSource) {
        field.dataSource = 'classes';
      }
      // Classes and races are typically single-select; spells/items/skills are lists
      field.isArray = field.dataSource !== 'classes' && field.dataSource !== 'races';
    }
    if (field.type === 'resource_tracker') {
      field.isTokenBar = true;
      field.isArray = false;
    }
    if (field.type === 'boolean' && typeof field.value !== 'boolean') {
      field.value = false;
    }
    this.emitChanges();
  }

  onArrayToggle(field: FieldDefinition): void {
    if (field.isArray && !Array.isArray(field.value)) {
      field.value = [];
    } else if (!field.isArray && Array.isArray(field.value)) {
      field.value = '';
    }
    this.emitChanges();
  }

  onLabelChange(field: FieldDefinition, index: number): void {
    if (!field.key || field.key.startsWith('field_')) {
      field.key = this.slugify(field.label);
    }
    this.emitChanges();
  }

  emitChanges(): void {
    this.onSchemaChange.emit([...this.fields]);
  }

  private normalizeField(raw: any): FieldDefinition {
    const label = raw.label || raw.name || '';
    const isCompendium = raw.type === 'entity_reference';

    return {
      key: raw.key || this.slugify(label || 'field'),
      label: label,
      type: (raw.type as FieldType) || 'string',
      value: raw.value ?? raw.defaultValue ?? (raw.isArray ? [] : ''),
      isArray: raw.isArray ?? isCompendium,
      dataSource: raw.dataSource || (isCompendium ? 'spells' : undefined),
      isTokenBar: raw.isTokenBar ?? false,
      layout: {
        colSpan: raw.layout?.colSpan ?? (raw.type === 'textarea' || raw.type === 'entity_reference' ? 12 : 4),
        rowSpan: raw.layout?.rowSpan ?? (raw.type === 'textarea' ? 2 : 1),
        section: raw.layout?.section ?? 'General',
        page: raw.layout?.page ?? 'Main',
        variant: raw.layout?.variant ?? 'default',
        theme: raw.layout?.theme
      }
    };
  }

  private slugify(text: string): string {
    return text
      .toString()
      .toLowerCase()
      .trim()
      .normalize('NFD')
      .replace(/[\u0300-\u036f]/g, '')
      .replace(/[^a-z0-9_]/g, '_')
      .replace(/_+/g, '_');
  }
}