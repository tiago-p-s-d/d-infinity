import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../../environments/environment';
import { Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class ItemGroupService {
  
  private apiUrl = `${environment.apiUrl}/item/groups`;

  constructor(private http: HttpClient) {}


  getGroups(): Observable<any[]> {
    return this.http.get<any[]>(this.apiUrl);
  }

  createGroup(name: string): Observable<any> {
    return this.http.post<any>(this.apiUrl, { name });
  }
}