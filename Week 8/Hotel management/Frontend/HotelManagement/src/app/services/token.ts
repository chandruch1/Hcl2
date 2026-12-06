import { Injectable } from '@angular/core';
import { AdminLoginResponseDto } from '../Auth/admin-login/admin-login';
import { SafeResourceUrl } from '@angular/platform-browser';
import { AuthTokenResponseDto } from './admin/auth';

@Injectable({
  providedIn: 'root'
})
export class Token {

  private tokenKey = 'token';
  private Role = 'role';
  private RefreshToken = 'refreshtoken';

  saveSession(response: AuthTokenResponseDto): void {
    sessionStorage.setItem(this.tokenKey, response.accessToken);
    sessionStorage.setItem(this.Role,response.role);
    sessionStorage.setItem(this.RefreshToken,response.refreshToken);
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

  getRefreshToken() : string | null {
    return sessionStorage.getItem(this.RefreshToken)
  }
}