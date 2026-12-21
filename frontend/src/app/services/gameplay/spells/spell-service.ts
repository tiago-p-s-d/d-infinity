import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class SpellService {
  private apiUrl = `${environment.apiUrl}/spell`;

  constructor(private http: HttpClient) { }

  private getHeaders(): HttpHeaders {
    return new HttpHeaders({ 
      'Authorization': `Bearer ${localStorage.getItem('token')}` 
    });
  }

  // Usado no Spell Forge (retorna apenas as do criador)
  getSpells(): Observable<any[]> {
    return this.http.get<any[]>(this.apiUrl, { headers: this.getHeaders() });
  }

  // Usado na Ficha de Personagem (retorna o compêndio disponível para a campanha)
  getCompendiumSpells(campaignId?: number): Observable<any[]> {
    let params = new HttpParams();
    if (campaignId) {
      params = params.set('campaignId', campaignId.toString());
    }

    return this.http.get<any[]>(`${this.apiUrl}/compendium`, { 
      headers: this.getHeaders(),
      params 
    });
  }

  create(spell: any): Observable<any> {
    return this.http.post<any>(this.apiUrl, spell, { headers: this.getHeaders() });
  }

  update(id: number, spell: any): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/${id}`, spell, { headers: this.getHeaders() });
  }

  delete(id: number): Observable<any> {
    return this.http.delete<any>(`${this.apiUrl}/${id}`, { headers: this.getHeaders() });
  }
}