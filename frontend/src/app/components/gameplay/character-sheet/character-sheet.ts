import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { SheetService } from '../../../services/gameplay/character-sheet/sheet-service';
import { EditButton } from '../../layout/edit-button/edit-button';
import { DeleteButton } from '../../layout/delete-button/delete-button';
import { FieldBuilder } from '../../global/field-builder/field-builder';
import { CharacterSheetRenderer } from '../../global/character-sheet-renderer/character-sheet-renderer';
import { Header } from '../../layout/header/header';
import { FieldDefinition } from '../../../interfaces/field-schema.model';

@Component({
  selector: 'app-character-sheet',
  standalone: true,
  imports: [
    Header,
    CommonModule,
    ReactiveFormsModule,
    DeleteButton,
    EditButton,
    FieldBuilder,
    CharacterSheetRenderer
  ],
  templateUrl: './character-sheet.html',
  styleUrl: './character-sheet.scss',
})
export class CharacterSheet implements OnInit {
  sheetForm!: FormGroup;
  sheets = signal<any[]>([]);
  isEditing = false;
  editingId: number | null = null;

  currentFields: FieldDefinition[] = [];

  constructor(private fb: FormBuilder, private sheetService: SheetService) { }

  ngOnInit(): void {
    this.initForm();
    this.loadSheets();
  }

  initForm(): void {
    this.sheetForm = this.fb.group({
      name: ['', [Validators.required]],
      template: ['']
    });
  }

  updateSchema(fields: FieldDefinition[]): void {
    this.currentFields = fields;
  }

  onVisualLayoutChange(fields: FieldDefinition[]): void {
    this.currentFields = [...fields];
  }

  get previewValues(): Record<string, any> {
    const vals: Record<string, any> = {};
    for (const f of this.currentFields) {
      if (f.key) vals[f.key] = f.value ?? '';
    }
    return vals;
  }

  onSubmit(): void {
    if (this.sheetForm.valid && (this.currentFields.length > 0 || (this.sheetForm.value.template || '').trim().length > 0)) {
      const raw = this.sheetForm.value;

      // Base payload matching the database schema
      const payload: any = {
        name: raw.name,
        definitions: JSON.stringify(this.currentFields),
        template: raw.template?.trim() || null
      };

      if (this.isEditing && this.editingId !== null) {
        // Essential: The .NET controller checks if (id != model.Id).
        // Including the matching 'id' prevents the RFC 9110 Bad Request (400) error.
        payload.id = this.editingId;

        this.sheetService.update(this.editingId, payload).subscribe({
          next: (res) => {
            this.sheets.update(list => list.map(m => m.id === this.editingId ? res : m));
            this.resetForm();
          },
          error: (err) => {
            console.error('Update failed:', err);
          }
        });
      } else {
        this.sheetService.create(payload).subscribe({
          next: (res) => {
            this.sheets.update(list => [res, ...list]);
            this.resetForm();
          },
          error: (err) => {
            console.error('Create failed:', err);
          }
        });
      }
    } else if (this.currentFields.length === 0) {
      alert('Please add at least one attribute definition.');
    }
  }

  onEdit(sheet: any): void {
    this.isEditing = true;
    this.editingId = sheet.id;

    this.sheetForm.patchValue({
      name: sheet.name,
      template: sheet.template || ''
    });

    try {
      this.currentFields = typeof sheet.definitions === 'string'
        ? JSON.parse(sheet.definitions)
        : (sheet.definitions || []);
    } catch {
      this.currentFields = [];
    }
  }

  onDelete(sheet: any): void {
    if (confirm(`Are you sure you want to delete the system "${sheet.name}"?`)) {
      this.sheetService.delete(sheet.id).subscribe({
        next: () => {
          this.sheets.update(list => list.filter(s => s.id !== sheet.id));
        },
        error: (err) => {
          console.error('Delete failed:', err);
        }
      });
    }
  }

  loadSheets(): void {
    this.sheetService.getsheets().subscribe({
      next: (data) => this.sheets.set(data),
      error: (err) => console.error('Failed to load sheets:', err)
    });
  }

  resetForm(): void {
    this.isEditing = false;
    this.editingId = null;
    this.currentFields = [];
    this.sheetForm.reset();
  }
}