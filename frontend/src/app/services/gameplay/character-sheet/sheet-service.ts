import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class SheetService {
  private apiUrl = `${environment.apiUrl}/character-sheet-model`;

  constructor(private http: HttpClient) {}


  getsheets(): Observable<any[]> {
    return this.http.get<any[]>(this.apiUrl);
  }

  getsheetById(id: number): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/${id}`);
  }

  create(sheet: any): Observable<any> {
    return this.http.post<any>(this.apiUrl, sheet);
  }

  update(id: number, sheet: any): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/${id}`, sheet);
  }

  delete(id: number): Observable<any> {
    return this.http.delete<any>(`${this.apiUrl}/${id}`);
  }
}
