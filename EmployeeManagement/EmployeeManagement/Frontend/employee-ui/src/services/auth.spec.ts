import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { AuthService, LoginDto, AuthResponse } from './auth';

describe('AuthService', () => {
  let service: AuthService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [AuthService]
    });
    service = TestBed.inject(AuthService);
    httpMock = TestBed.inject(HttpTestingController);
    
    // Clear localStorage before each test
    localStorage.clear();
  });

  afterEach(() => {
    httpMock.verify();
    localStorage.clear();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should login successfully and store token', () => {
    const loginDto: LoginDto = { email: 'test@example.com', password: 'password123' };
    const mockResponse: AuthResponse = {
      status: 'success',
      message: 'Login successful',
      token: 'test-token-123',
      user: { id: 1, name: 'Test User', email: 'test@example.com' }
    };

    service.login(loginDto).subscribe(response => {
      expect(response).toEqual(mockResponse);
      expect(service.getToken()).toBe('test-token-123');
      expect(service.isAuthenticated()).toBe(true);
    });

    const req = httpMock.expectOne('https://localhost:7046/api/auth/login');
    expect(req.request.method).toBe('POST');
    req.flush(mockResponse);
  });

  it('should logout successfully and clear token', () => {
    // Set a token first
    localStorage.setItem('auth_token', 'test-token');
    
    const mockResponse: AuthResponse = {
      status: 'success',
      message: 'Logout successful'
    };

    service.logout().subscribe(response => {
      expect(response).toEqual(mockResponse);
      expect(service.getToken()).toBeNull();
      expect(service.isAuthenticated()).toBe(false);
    });

    const req = httpMock.expectOne('https://localhost:7046/api/auth/logout');
    expect(req.request.method).toBe('POST');
    expect(req.request.headers.get('Authorization')).toBe('Bearer test-token');
    req.flush(mockResponse);
  });

  it('should check authentication status', () => {
    expect(service.isAuthenticated()).toBe(false);
    
    localStorage.setItem('auth_token', 'test-token');
    expect(service.isAuthenticated()).toBe(true);
  });

  it('should clear authentication data', () => {
    localStorage.setItem('auth_token', 'test-token');
    localStorage.setItem('auth_user', JSON.stringify({ id: 1, name: 'Test' }));
    
    service.clearAuth();
    
    expect(service.getToken()).toBeNull();
    expect(service.getUser()).toBeNull();
    expect(service.isAuthenticated()).toBe(false);
  });
});
