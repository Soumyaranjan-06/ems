import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, BehaviorSubject } from 'rxjs';
import { tap } from 'rxjs/operators';
import { LoginRequest, LoginResponse, User } from '../models/auth.model';
import { environment } from '../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = `${environment.apiUrl}/auth`;
  private tokenKey = 'accessToken';
  private refreshTokenKey = 'refreshToken';
  private userKey = 'currentUser';
  
  // Observable to track authentication state
  private isAuthenticatedSubject = new BehaviorSubject<boolean>(this.hasToken());
  public isAuthenticated$ = this.isAuthenticatedSubject.asObservable();

  private currentUserSubject = new BehaviorSubject<User | null>(this.getUser());
  public currentUser$ = this.currentUserSubject.asObservable();

  constructor(private http: HttpClient) {}

  // Login - Using unified login endpoint
  login(loginDto: LoginRequest): Observable<LoginResponse> {
    console.log('🔐 Unified Auth - Login attempt:', {
      url: `${this.apiUrl}/unified-login`,
      email: loginDto.email
    });
    
    return this.http.post<LoginResponse>(`${this.apiUrl}/unified-login`, loginDto).pipe(
      tap(response => {
        console.log('✅ Unified Auth - Login response:', response);
        
        if (response.status === 'success' && response.data) {
          // Store tokens
          this.setToken(response.data.accessToken);
          this.setRefreshToken(response.data.refreshToken);
          
          // Create user object
          const user: User = {
            employeeId: response.data.employeeId,
            name: response.data.name,
            email: response.data.email,
            role: response.data.role,
            designation: response.data.designation,
            profileUrl: response.data.profileUrl
          };
          
          // Store user and update observables
          this.setUser(user);
          this.isAuthenticatedSubject.next(true);
          this.currentUserSubject.next(user);
          
          console.log('✅ Unified Auth - User authenticated:', {
            employeeId: user.employeeId,
            name: user.name,
            role: user.role,
            designation: user.designation
          });
        } else {
          console.error('❌ Unified Auth - Invalid response format:', response);
          throw new Error('Invalid login response format');
        }
      })
    );
  }

  // Logout - Using unified logout endpoint
  logout(): Observable<any> {
    const refreshToken = this.getRefreshToken();
    console.log('🚪 Unified Auth - Logout attempt');
    
    return this.http.post(`${this.apiUrl}/unified-logout`, { refreshToken }).pipe(
      tap(() => {
        console.log('✅ Unified Auth - Logout successful');
        this.clearAuth();
      })
    );
  }

  // Refresh token - Using unified refresh endpoint
  refreshToken(): Observable<LoginResponse> {
    const refreshToken = this.getRefreshToken();
    console.log('🔄 Unified Auth - Token refresh attempt');
    
    return this.http.post<LoginResponse>(`${this.apiUrl}/refresh`, { refreshToken }).pipe(
      tap(response => {
        if (response.status === 'success' && response.data) {
          this.setToken(response.data.accessToken);
          this.setRefreshToken(response.data.refreshToken);
          console.log('✅ Unified Auth - Token refreshed successfully');
        } else {
          console.error('❌ Unified Auth - Token refresh failed');
          this.clearAuth();
        }
      })
    );
  }

  // Token management
  private setToken(token: string): void {
    localStorage.setItem(this.tokenKey, token);
  }

  getToken(): string | null {
    return localStorage.getItem(this.tokenKey);
  }

  private setRefreshToken(token: string): void {
    localStorage.setItem(this.refreshTokenKey, token);
  }

  getRefreshToken(): string | null {
    return localStorage.getItem(this.refreshTokenKey);
  }

  private hasToken(): boolean {
    return !!this.getToken();
  }

  // User management
  private setUser(user: User): void {
    localStorage.setItem(this.userKey, JSON.stringify(user));
  }

  getUser(): User | null {
    const user = localStorage.getItem(this.userKey);
    return user ? JSON.parse(user) : null;
  }

  getUserRole(): 'Admin' | 'ProjectAdmin' | 'Employee' | null {
    const user = this.getUser();
    return user ? user.role : null;
  }

  isAdmin(): boolean {
    return this.getUserRole() === 'Admin';
  }

  isProjectAdmin(): boolean {
    return this.getUserRole() === 'ProjectAdmin';
  }

  isEmployee(): boolean {
    return this.getUserRole() === 'Employee';
  }

  // Check if user has admin or project admin privileges
  hasAdminAccess(): boolean {
    return this.isAdmin() || this.isProjectAdmin();
  }

  // Clear authentication data
  clearAuth(): void {
    localStorage.removeItem(this.tokenKey);
    localStorage.removeItem(this.refreshTokenKey);
    localStorage.removeItem(this.userKey);
    this.isAuthenticatedSubject.next(false);
    this.currentUserSubject.next(null);
  }

  // Check if user is authenticated
  isAuthenticated(): boolean {
    return this.hasToken();
  }
}

