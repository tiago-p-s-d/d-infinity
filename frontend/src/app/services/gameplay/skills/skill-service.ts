import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class SkillService {
  private apiUrl = `${environment.apiUrl}/skill`;

  constructor(private http: HttpClient) {}


  getSkills(): Observable<any[]> {
    return this.http.get<any[]>(this.apiUrl);
  }

  create(skill: any): Observable<any> {
    return this.http.post<any>(this.apiUrl, skill);
  }

  update(id: number, skill: any): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/${id}`, skill);
  }

  delete(id: number): Observable<any> {
    return this.http.delete<any>(`${this.apiUrl}/${id}`);
  }
}
