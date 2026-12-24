import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class CurrencyService {
  private apiUrl = `${environment.apiUrl}/currency`;

  constructor(private http: HttpClient) {}




  getCurrencies(): Observable<any[]> {
    return this.http.get<any[]>(this.apiUrl);
  }


  getCurrencyById(id: number): Observable<any> {
    return this.http.get<any>(`${this.apiUrl}/${id}`);
  }


  create(currency: any): Observable<any> {
    return this.http.post<any>(this.apiUrl, currency);
  }


  update(id: number, currency: any): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/${id}`, currency);
  }


  delete(id: number): Observable<any> {
    return this.http.delete<any>(`${this.apiUrl}/${id}`);
  }
}
