import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { GigItem, CreateGigDto } from '../models/gig.model';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class GigService {
  private apiUrl = `${environment.apiUrl}/gigs`;

  constructor(private http: HttpClient) { }

  getAll(): Observable<GigItem[]> {
    return this.http.get<GigItem[]>(this.apiUrl);
  }

  getById(id: string): Observable<GigItem> {
    return this.http.get<GigItem>(`${this.apiUrl}/${id}`);
  }

  create(gig: CreateGigDto): Observable<any> {
    return this.http.post(this.apiUrl, gig);
  }

  complete(id: string): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}/complete`, {});
  }
}