import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { signal } from '@angular/core';
import { environment } from '../../../../environments/environment';
import { MapToken, CreateMapTokenDto } from '../../../interfaces/map-token.model';

@Injectable({
  providedIn: 'root',
})
export class MapTokenService {
  private apiUrl = `${environment.apiUrl}/MapTokens`;

  tokens = signal<MapToken[]>([]);
  isLoading = signal<boolean>(false);

  constructor(private http: HttpClient) {}


  loadTokensByMap(mapId: number, campaignId: number): Observable<MapToken[]> {
    this.isLoading.set(true);
    return this.http.get<MapToken[]>(`${this.apiUrl}/map/${mapId}`, { params: { campaignId } }).pipe(
      tap((data) => {
        this.tokens.set(data);
        this.isLoading.set(false);
      })
    );
  }

  createToken(dto: CreateMapTokenDto): Observable<MapToken> {
    return this.http.post<MapToken>(this.apiUrl, dto).pipe(
      tap((created) => this.addTokenIfMissing(created))
    );
  }

  /** Idempotente: o criador recebe o token tanto na resposta HTTP quanto no broadcast do hub. */
  addTokenIfMissing(token: MapToken): void {
    this.tokens.update((list) => (list.some((t) => t.id === token.id) ? list : [...list, token]));
  }

  updateTokenPositionInMemory(tokenId: number, coordX: number, coordY: number): void {
    this.tokens.update((list) =>
      list.map((t) => (t.id === tokenId ? { ...t, coordX, coordY } : t))
    );
  }

  deleteToken(tokenId: number, campaignId: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${tokenId}`, { params: { campaignId } }).pipe(
      tap(() => this.removeTokenInMemory(tokenId))
    );
  }

  removeTokenInMemory(tokenId: number): void {
    this.tokens.update((list) => list.filter((t) => t.id !== tokenId));
  }
}