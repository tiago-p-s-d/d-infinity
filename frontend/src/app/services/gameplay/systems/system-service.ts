import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';

export interface SystemModel {
  id: number;
  name: string;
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

  createSystem(payload: any): Observable<any> {
    return this.http.post<any>(this.apiUrl, payload);
  }
}
