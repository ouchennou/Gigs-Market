import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private currentUserId = new BehaviorSubject<string | null>(null);
  currentUser$ = this.currentUserId.asObservable();

  setCurrentUser(userId: string) {
    this.currentUserId.next(userId);
    localStorage.setItem('currentUserId', userId);
  }

  getCurrentUserId(): string | null {
    return localStorage.getItem('currentUserId');
  }
}