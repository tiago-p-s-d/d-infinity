import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';

export interface SystemModel {
  id: number;
  name: string;
  isGlobal?: boolean;
}

@Injectable({
  providedIn: 'root',
})
export class SystemService {
  private apiUrl = `${environment.apiUrl}/system`;

  constructor(private http: HttpClient) {}


  getSystems(): Observable<any[]> {
    return this.http.get<any[]>(this.apiUrl);
  }

  getSystemDetails(id: number): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/${id}/details`);
  }

  createSystem(payload: any): Observable<any> {
    return this.http.post<any>(this.apiUrl, payload);
  }

  cloneSystem(id: number, name?: string): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/${id}/clone`, name ? { name } : {});
  }

  deleteSystem(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
