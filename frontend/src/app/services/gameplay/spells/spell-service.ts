import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class SpellService {
  private apiUrl = `${environment.apiUrl}/spell`;

  constructor(private http: HttpClient) { }


  // Usado no Spell Forge (retorna apenas as do criador)
  getSpells(): Observable<any[]> {
    return this.http.get<any[]>(this.apiUrl);
  }

  // Usado na Ficha de Personagem (retorna o compêndio disponível para a campanha)
  getCompendiumSpells(campaignId?: number): Observable<any[]> {
    let params = new HttpParams();
    if (campaignId) {
      params = params.set('campaignId', campaignId.toString());
    }

    return this.http.get<any[]>(`${this.apiUrl}/compendium`, { params });
  }

  create(spell: any): Observable<any> {
    return this.http.post<any>(this.apiUrl, spell);
  }

  update(id: number, spell: any): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/${id}`, spell);
  }

  delete(id: number): Observable<any> {
    return this.http.delete<any>(`${this.apiUrl}/${id}`);
  }
}