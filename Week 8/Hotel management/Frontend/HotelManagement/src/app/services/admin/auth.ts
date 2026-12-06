import { Injectable , inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment.development';
import { AdminLogindto, AdminLoginResponseDto, ChangePassworddto , ChangePasswordResponseDto } from '../../Auth/admin-login/admin-login';
import { Observable } from 'rxjs';

export interface AuthTokenResponseDto {
  accessToken: string;
  refreshToken: string;
  role: string;
}

@Injectable({
  providedIn: 'root'
})
export class Auth {
    private Url = `${environment.apiUrl}/Auth`;

    private http = inject(HttpClient);

    adminLogin(data:AdminLogindto) : Observable<AuthTokenResponseDto>{
        return this.http.post<AuthTokenResponseDto>(`${this.Url}/User-login`,data);
    }

    refreshToken(refreshToken: string): Observable<AuthTokenResponseDto> {
      return this.http.post<AuthTokenResponseDto>(
        `${this.Url}/refresh`,
        { refreshToken: refreshToken }
      );
    }
    ChangePassword(data : ChangePassworddto) : Observable<ChangePasswordResponseDto>{
        return this.http.post<ChangePasswordResponseDto>(`${this.Url}/change-password`,data);
    } 

    logout(refreshToken: string): Observable<any> {
    return this.http.post( `${this.Url}/logout`,{ refreshToken } );
  }
}