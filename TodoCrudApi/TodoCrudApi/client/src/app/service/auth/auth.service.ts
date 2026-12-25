import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';

export interface AuthResponse {
  message: string;
  token?: string;
  resetToken?: string;
  user?: { id: number; firstName: string; lastName: string; email: string };
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly baseUrl = 'http://localhost:5021';
  private readonly tokenKey = 'auth_token';

  constructor(private http: HttpClient) {}

  register(payload: { firstName: string; lastName: string; email: string; password: string }): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.baseUrl}/api/auth/register`, payload);
  }

  login(payload: { email: string; password: string }): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.baseUrl}/api/auth/login`, payload).pipe(
      tap(res => {
        if (res.token) {
          if (res.token) localStorage.setItem(this.tokenKey, res.token);
          if (res.user) localStorage.setItem('auth_user', JSON.stringify(res.user));

        }
      })
    );
  }

  forgotPassword(email: string): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.baseUrl}/api/auth/forgot-password`, { email });
  }

  resetPassword(payload: { email: string; token: string; newPassword: string }): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.baseUrl}/api/auth/reset-password`, payload);
  }

  getSwaggerUrl(): string {
    return `${this.baseUrl}/swagger`;
  }

  logout(): void {
    localStorage.removeItem(this.tokenKey);
  }

  isLoggedIn(): boolean {
    return !!localStorage.getItem(this.tokenKey);
  }




//Add a helper so your marketplace knows who the logged-in user is (needed for sellerId and senderId).

getCurrentUser(): { id: number; firstName: string; lastName: string; email: string } | null {
  const raw = localStorage.getItem('auth_user');
  return raw ? JSON.parse(raw) : null;
}


}
