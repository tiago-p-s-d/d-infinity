import { Component, OnInit, OnDestroy, inject, signal, effect } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { ActivatedRoute } from '@angular/router';
import { Subscription, switchMap, of, forkJoin, catchError } from 'rxjs'; 
import { BoardViewer } from './board-viewer/board-viewer';
import { Chat } from './chat/chat';
import { ChatService } from '../../../services/gameplay/chat/chat-service';
import { Auth } from '../../../services/auth/auth';
import { SheetService } from '../../../services/gameplay/character-sheet/sheet-service';
import { CharacterSheetRenderer, SheetCompendium } from '../../global/character-sheet-renderer/character-sheet-renderer';
import { CampaignMap } from '../../../interfaces/map.model';
import { environment } from '../../../../environments/environment';

@Component({
  selector: 'app-session-room',
  standalone: true,
  imports: [CommonModule, FormsModule, BoardViewer, Chat, CharacterSheetRenderer],
  templateUrl: './session-room.html',
  styleUrl: './session-room.scss',
})
export class SessionRoom implements OnInit, OnDestroy {
  private route = inject(ActivatedRoute);
  private http = inject(HttpClient);
  public chatService = inject(ChatService);
  private auth = inject(Auth);
  private sheetService = inject(SheetService);

  campaignId = signal<number>(0);
  currentMapUrl = signal<string>('');
  currentMapId = signal<number>(0);
  currentGridCellSize = signal<number>(70);
  isDm = signal<boolean>(false);

  currentUserId = signal<number>(0);
  currentCharacterSheetId = signal<number>(0);

  showSheetModal = signal<boolean>(false);
  activeSheet = signal<any | null>(null);
  parsedDefinitions = signal<any[]>([]);
  parsedValues = signal<Record<string, any>>({});
  sheetCompendium = signal<SheetCompendium>({ classes: [], races: [], spells: [], skills: [], items: [] });
  savingSheet = signal<boolean>(false);

  private userSub?: Subscription;

  constructor() {
    effect(() => {
      const state = this.chatService.mapState();
      if (state && state.campaignId === this.campaignId() && state.mapUrl) {
        this.currentMapId.set(state.mapId);
        this.currentMapUrl.set(state.mapUrl);
        if (state.gridCellSize && state.gridCellSize > 0) {
          this.currentGridCellSize.set(state.gridCellSize);
        }
      }
    });
  }

  ngOnInit(): void {
    this.userSub = this.auth.user$.subscribe((user) => {
      if (user?.id) {
        const userId = Number(user.id);
        this.currentUserId.set(userId);
        this.loadUserSheet(userId);
      }
    });

    const routeId = this.route.snapshot.paramMap.get('id');
    if (routeId) {
      const id = Number(routeId);
      this.campaignId.set(id);
      this.chatService.startConnection(id);
      this.loadCampaignData(id);
    }
  }

  ngOnDestroy(): void {
    this.userSub?.unsubscribe();
    const cId = this.campaignId();
    if (cId > 0) {
      this.chatService.stopConnection(cId);
    }
  }


  private loadCampaignData(id: number): void {
    this.http
      .get<any>(`${environment.apiUrl}/Campaign/${id}`)
      .subscribe({
        next: (res) => {
          this.isDm.set(Boolean(res.isDm));
          if (res.currentMap) {
            this.currentMapId.set(res.currentMap.id);
            this.currentMapUrl.set(res.currentMap.mapImage);
            if (res.currentMap.gridCellSize) {
              this.currentGridCellSize.set(res.currentMap.gridCellSize);
            }
          }
        },
        error: (err) => console.error('Error loading campaign data:', err),
      });
  }

  private loadUserSheet(userId: number): void {
    const cId = this.campaignId();

    this.http
      .get<any[]>(`${environment.apiUrl}/character-sheet`)
      .subscribe({
        next: (sheets) => {
          const mySheet = sheets.find(
            (s) => (s.playerId === userId || s.userId === userId) &&
              (!s.campaignId || s.campaignId === cId)
          ) || sheets.find((s) => s.playerId === userId || s.userId === userId);

          if (mySheet?.id) {
            this.currentCharacterSheetId.set(mySheet.id);
          }
        },
        error: (err) => console.error('Error loading user character sheet:', err),
      });
  }

  openSheetByToken(sheetId: number): void {
    this.http.get<any>(`${environment.apiUrl}/character-sheet/${sheetId}`) 
      .pipe( 
        switchMap((response) => { 
          const sheet = Array.isArray(response) ? response[0] : response; 
          if (!sheet) return of(null); 

          if (sheet.model?.definitions) { 
            return of({ sheet, model: sheet.model }); 
          } else if (sheet.modelId) { 
            return this.sheetService.getsheetById(sheet.modelId).pipe( 
              switchMap((model) => of({ sheet, model })) 
            ); 
          } 

          return of({ sheet, model: null }); 
        }) 
      ) 
      .subscribe({ 
        next: (result) => { 
          if (!result || !result.sheet) return; 

          const { sheet, model } = result; 
          sheet.model = model; 
          this.activeSheet.set(sheet); 

          let vals: Record<string, any> = {};
          if (typeof sheet.values === 'string') {
            try { vals = JSON.parse(sheet.values); } catch { vals = {}; }
          } else if (typeof sheet.values === 'object' && sheet.values !== null) {
            vals = { ...sheet.values };
          }
          this.parsedValues.set(vals);

          let defs: any[] = [];
          if (model?.definitions) { 
            if (typeof model.definitions === 'string') { 
              try { defs = JSON.parse(model.definitions); } catch { defs = []; } 
            } else if (Array.isArray(model.definitions)) { 
              defs = model.definitions; 
            } 
          } 

          if (defs.length === 0 && Object.keys(vals).length > 0) { 
            defs = Object.keys(vals).map((key) => ({ 
              key,
              label: key,
              name: key, 
              type: typeof vals[key] === 'number' || !isNaN(Number(vals[key])) ? 'number' : 'string', 
            })); 
          } 

          this.parsedDefinitions.set(defs);
          this.loadSheetCompendium();
          this.showSheetModal.set(true);
        },
        error: (err) => console.error('Erro ao carregar a ficha ou o modelo:', err) 
      });
  }

  loadSheetCompendium(): void {
    forkJoin({
      classes: this.http.get<any[]>(`${environment.apiUrl}/class`).pipe(catchError(() => of([]))),
      races: this.http.get<any[]>(`${environment.apiUrl}/races`).pipe(catchError(() => of([]))),
      spells: this.http.get<any[]>(`${environment.apiUrl}/spell`).pipe(catchError(() => of([]))),
      skills: this.http.get<any[]>(`${environment.apiUrl}/skill`).pipe(catchError(() => of([]))),
      items: this.http.get<any[]>(`${environment.apiUrl}/item`).pipe(catchError(() => of([]))),
    }).subscribe((res) => {
      this.sheetCompendium.set({
        classes: res.classes || [],
        races: res.races || [],
        spells: res.spells || [],
        skills: res.skills || [],
        items: res.items || [],
      });
    });
  }

  // Guarda as alterações da ficha no backend
  saveSheetChanges(): void {
    const sheet = this.activeSheet();
    if (!sheet) return;

    this.savingSheet.set(true);

    const payload = {
      characterName: sheet.characterName,
      values: JSON.stringify(this.parsedValues())
    };

    this.http.put(`${environment.apiUrl}/character-sheet/${sheet.id}`, payload).subscribe({
      next: () => {
        this.savingSheet.set(false);
        this.showSheetModal.set(false);
      },
      error: (err) => {
        this.savingSheet.set(false);
        console.error('Erro ao guardar ficha:', err);
        alert('Não foi possível guardar a ficha.');
      }
    });
  }

  onMapSelected(map: CampaignMap): void {
    this.currentMapId.set(map.id);
    this.currentMapUrl.set(map.mapImage);
    const gridSize = (map as any).gridCellSize || this.currentGridCellSize();
    this.currentGridCellSize.set(gridSize);
    this.chatService.updateMapState(this.campaignId(), map.id, map.mapImage, 1.0, gridSize);
  }

  onMapChanged(newMapUrl: string): void {
    if (!this.isDm()) return;
    this.currentMapUrl.set(newMapUrl);
    this.chatService.updateMapState(this.campaignId(), this.currentMapId(), newMapUrl, 1.0, this.currentGridCellSize());
  }



  onTokenMoved(payload: { tokenId: number; coordX: number; coordY: number }): void {
    this.chatService.moveToken(this.campaignId(), payload);
  }
}