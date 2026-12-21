import { Component, Input, Output, EventEmitter, OnChanges, OnInit, SimpleChanges, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { CampaignService } from '../../../../services/campaign/campaign.service';
import { SpellService } from '../../../../services/gameplay/spells/spell-service';
import { SkillService } from '../../../../services/gameplay/skills/skill-service';

export interface CompendiumEntity {
  id: number;
  name: string;
}

@Component({
  selector: 'app-sheet-edit-modal',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './sheet-edit-modal.html',
  styleUrl: './sheet-edit-modal.scss',
})
export class SheetEditModal implements OnInit, OnChanges {
  @Input() sheet: any = null;
  @Input() definitions: any[] = [];
  @Output() saved = new EventEmitter<void>();
  @Output() closed = new EventEmitter<void>();

  sheetForm!: FormGroup;
  loading = signal(false);

  // Stored compendium collections loaded on demand
  compendiumData: Record<string, CompendiumEntity[]> = {
    spells: [],
    skills: []
  };

  constructor(
    private fb: FormBuilder,
    private campaignService: CampaignService,
    private spellService: SpellService,
    private skillService: SkillService
  ) { }

  ngOnInit(): void {
    this.resolveCompendiumDependencies();
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (this.sheet && this.definitions && this.definitions.length > 0) {
      this.resolveCompendiumDependencies();
      this.buildForm();
    }
  }

  /**
   * Scans field definitions and queries only the required compendium endpoints
   */
  private resolveCompendiumDependencies(): void {
    if (!this.definitions || this.definitions.length === 0) return;

    const dataSourcesNeeded = new Set<string>();

    for (const field of this.definitions) {
      if (field.type === 'entity_reference' && field.dataSource) {
        dataSourcesNeeded.add(field.dataSource);
      }
    }

    const campaignId = this.sheet?.campaignId ?? this.sheet?.CampaignId ?? this.sheet?.id_campaign;

    // Fetch spells through the dedicated compendium endpoint
    if (dataSourcesNeeded.has('spells') && this.compendiumData['spells'].length === 0) {
      this.spellService.getCompendiumSpells(campaignId).subscribe({
        next: (response: any) => {
          this.compendiumData['spells'] = Array.isArray(response) ? response : [];
        },
        error: (err: any) => {
          console.error('Failed to load compendium spells:', err);
        }
      });
    }

    // Fetch skills if required
    if (dataSourcesNeeded.has('skills') && this.compendiumData['skills'].length === 0) {
      this.skillService.getSkills().subscribe({
        next: (data: any) => {
          this.compendiumData['skills'] = Array.isArray(data) ? data : [];
        },
        error: (err: any) => {
          console.error('Failed to load compendium skills:', err);
        }
      });
    }
  }

  buildForm(): void {
    const rawValues = this.sheet?.Values ?? this.sheet?.values ?? '{}';
    let currentValues: Record<string, any> = {};

    try {
      currentValues = typeof rawValues === 'string'
        ? JSON.parse(rawValues)
        : (rawValues || {});
    } catch {
      currentValues = {};
    }

    const characterNameVal = this.sheet?.characterName ?? this.sheet?.CharacterName ?? '';
    const controls: Record<string, any> = {
      characterName: [characterNameVal, Validators.required]
    };

    for (const field of this.definitions) {
      const fieldKey = field.key || field.name;
      if (!fieldKey) continue;

      let initialValue = currentValues[fieldKey];

      if (field.type === 'entity_reference' && field.isArray) {
        if (Array.isArray(initialValue)) {
          initialValue = initialValue.map(v => Number(v)).filter(v => !isNaN(v));
        } else if (typeof initialValue === 'string' && initialValue.trim().length > 0) {
          initialValue = initialValue.split(',').map(s => Number(s.trim())).filter(v => !isNaN(v));
        } else {
          initialValue = [];
        }
      } else if (initialValue === undefined || initialValue === null) {
        initialValue = field.isArray ? [] : (field.type === 'boolean' ? false : (field.value ?? ''));
      }

      controls[fieldKey] = [initialValue];
    }

    this.sheetForm = this.fb.group(controls);
  }

  getSelectedIds(fieldKey: string): number[] {
    const value = this.sheetForm?.get(fieldKey)?.value;
    return Array.isArray(value) ? value : [];
  }

  isItemSelected(fieldKey: string, itemId: number): boolean {
    return this.getSelectedIds(fieldKey).includes(itemId);
  }

  addItem(fieldKey: string, selectElem: HTMLSelectElement): void {
    const selectedId = Number(selectElem.value);
    if (!selectedId || isNaN(selectedId)) return;

    const currentList = this.getSelectedIds(fieldKey);
    if (!currentList.includes(selectedId)) {
      this.sheetForm.get(fieldKey)?.setValue([...currentList, selectedId]);
    }

    selectElem.value = '';
  }

  removeItem(fieldKey: string, itemId: number): void {
    const currentList = this.getSelectedIds(fieldKey);
    this.sheetForm.get(fieldKey)?.setValue(currentList.filter(id => id !== itemId));
  }

  getAvailableEntities(source?: string): CompendiumEntity[] {
    const key = source || 'spells';
    return this.compendiumData[key] || [];
  }

  getEntityLabel(source: string | undefined, id: number): string {
    const list = this.getAvailableEntities(source);
    const match = list.find(item => item.id === id);
    return match ? match.name : `#${id}`;
  }

  onSave(): void {
    if (this.sheetForm.invalid) return;

    this.loading.set(true);
    const formValues = this.sheetForm.value;
    const { characterName, ...attributes } = formValues;

    const processedAttributes: Record<string, any> = {};

    for (const field of this.definitions) {
      const fieldKey = field.key || field.name;
      if (!fieldKey) continue;

      const rawVal = attributes[fieldKey];

      if (field.type === 'entity_reference' && field.isArray) {
        processedAttributes[fieldKey] = Array.isArray(rawVal)
          ? rawVal.map(Number).filter(n => !isNaN(n))
          : [];
      } else if (field.isArray) {
        if (typeof rawVal === 'string') {
          processedAttributes[fieldKey] = rawVal.split(',').map(s => s.trim()).filter(s => s.length > 0);
        } else {
          processedAttributes[fieldKey] = Array.isArray(rawVal) ? rawVal : [];
        }
      } else if (field.type === 'number' && rawVal !== '' && rawVal !== null && !isNaN(Number(rawVal))) {
        processedAttributes[fieldKey] = Number(rawVal);
      } else {
        processedAttributes[fieldKey] = rawVal;
      }
    }

    const sheetId = this.sheet?.id ?? this.sheet?.Id ?? 0;

    const payload = {
      id: sheetId,
      characterName: characterName,
      modelId: this.sheet?.modelId ?? this.sheet?.ModelId,
      campaignId: this.sheet?.campaignId ?? this.sheet?.CampaignId ?? this.sheet?.id_campaign,
      values: JSON.stringify(processedAttributes)
    };

    const request = sheetId > 0
      ? this.campaignService.updateSheet(sheetId, payload)
      : this.campaignService.createSheet(payload);

    request.subscribe({
      next: () => {
        this.loading.set(false);
        this.saved.emit();
      },
      error: (err: any) => {
        console.error('Error saving character sheet:', err);
        this.loading.set(false);
      }
    });
  }

  onBackdropClick(event: MouseEvent): void {
    if ((event.target as HTMLElement).classList.contains('modal-backdrop')) {
      this.closed.emit();
    }
  }

  getFieldType(type: string): string {
    return type === 'number' ? 'number' : 'text';
  }
}