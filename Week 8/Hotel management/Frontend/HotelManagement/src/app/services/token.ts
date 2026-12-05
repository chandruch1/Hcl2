import { Injectable } from '@angular/core';
import { AdminLoginResponseDto } from '../Auth/admin-login/admin-login';
import { SafeResourceUrl } from '@angular/platform-browser';

@Injectable({
  providedIn: 'root'
})
export class Token {

  private tokenKey = 'token';
  private Role = 'role';

  saveSession(response: AdminLoginResponseDto): void {
    sessionStorage.setItem(this.tokenKey, response.token);
    sessionStorage.setItem(this.Role,response.role);
  }

  getToken(): string | null {
    return sessionStorage.getItem(this.tokenKey);
  }

  getRole(): string | null {
    return sessionStorage.getItem(this.Role);
  }

  clearSession(): void {
    sessionStorage.removeItem(this.tokenKey);
  }
}