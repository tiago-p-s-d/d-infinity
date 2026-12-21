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
      isTokenBar: false
    });

    this.emitChanges();
  }

  removeField(index: number): void {
    this.fields.splice(index, 1);
    this.emitChanges();
  }

  onTypeChange(field: FieldDefinition): void {
    if (field.type === 'entity_reference') {
      if (!field.dataSource) {
        field.dataSource = 'spells';
      }
      // Compendiums are commonly stored as arrays of IDs
      field.isArray = true;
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
      isTokenBar: raw.isTokenBar ?? false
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