import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class RaceService {
  private apiUrl = `${environment.apiUrl}/races`;

  constructor(private http: HttpClient) {}


  getRaces(): Observable<any[]> {
    return this.http.get<any[]>(this.apiUrl);
  }

  create(race: any): Observable<any> {
    return this.http.post<any>(this.apiUrl, race);
  }

  update(id: number, race: any): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/${id}`, race);
  }

  delete(id: number): Observable<any> {
    return this.http.delete<any>(`${this.apiUrl}/${id}`);
  }
}
