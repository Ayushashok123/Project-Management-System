import { Injectable } from '@angular/core';
import { UserRole,RegisterRequest,LoginRequest,LoginResponse } from '../Models/auth';
import { environment } from '../../../environments/environment';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private apiUrl=`${environment.apiUrl}/Auth`;
  
  
  constructor(private http: HttpClient) {}

 


  login(data: LoginRequest): Observable<LoginResponse> {

    return this.http.post<LoginResponse>(`${this.apiUrl}/login`,data)
      .pipe(tap(response => {localStorage.setItem('token',response.token);}));
  }


  logout(): void {
    localStorage.removeItem('token');
  }


  getToken(): string | null {
    return localStorage.getItem('token');
  }


  isLoggedIn(): boolean {
    const token = this.getToken();
    if (!token) {
      return false;
    }

    try {
      const payload = this.decodeToken(token);
      const currentTime = Math.floor( Date.now() / 1000);

      if (payload.exp && payload.exp < currentTime) {

        this.logout();

        return false;
      }

      return true;

    } catch {
      this.logout();

      return false;
    }
  }


  getRole(): UserRole | null {
    const token = this.getToken();
    if (!token) {
      return null;
    }

    try {

      const payload = this.decodeToken(token);

      return payload[
        'http://schemas.microsoft.com/ws/2008/06/identity/claims/role'
      ] ?? null;

    } catch {

      return null;
    }
  }

  private decodeToken(token: string): any {

    const payload = token.split('.')[1];

    return JSON.parse(
      atob(
        payload
          .replace(/-/g, '+')
          .replace(/_/g, '/')
      )
    );
  }

  register(data:{name:string;email:string;password:string}){
    return this.http.post(`${this.apiUrl}/Register`,data,{responseType:'text'});
  }
}
