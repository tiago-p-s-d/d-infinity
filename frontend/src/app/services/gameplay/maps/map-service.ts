import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class MapService {
  private apiUrl = `${environment.apiUrl}/Maps`;
  private campaignApiUrl = `${environment.apiUrl}/Campaign`;

  constructor(private http: HttpClient) {}


  getMaps(campaignId?: number, systemId?: number): Observable<any[]> {
    const params: Record<string, string> = {};
    if (campaignId && campaignId > 0) params['campaignId'] = String(campaignId);
    if (systemId && systemId > 0) params['systemId'] = String(systemId);
    return this.http.get<any[]>(this.apiUrl, { params });
  }

  getMapById(id: number): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/${id}`);
  }

  createMap(map: any): Observable<any> {
    return this.http.post<any>(this.apiUrl, map);
  }

  deleteMap(id: number): Observable<any> {
    return this.http.delete<any>(`${this.apiUrl}/${id}`);
  }

  setActiveMap(campaignId: number, mapId: number): Observable<any> {
    return this.http.put<any>(
      `${this.campaignApiUrl}/${campaignId}/set-active-map/${mapId}`,
      {}
    );
  }
}