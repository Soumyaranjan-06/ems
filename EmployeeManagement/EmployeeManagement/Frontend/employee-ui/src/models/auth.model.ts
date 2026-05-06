/**
 * Authentication Models
 * Aligned with backend unified authentication API - 3 Role System
 */

export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  status: string;
  message: string;
  data: {
    employeeId: string;
    name: string;
    email: string;
    role: 'Admin' | 'ProjectAdmin' | 'Employee'; // 3 distinct roles
    designation: string; // Not used for role determination anymore
    profileUrl: string | null;
    accessToken: string;
    refreshToken: string;
    expiresIn: number;
  };
}

export interface User {
  employeeId: string;
  name: string;
  email: string;
  role: 'Admin' | 'ProjectAdmin' | 'Employee'; // 3 distinct roles
  designation: string; // Not used for role determination anymore
  profileUrl: string | null;
}

export interface RefreshTokenRequest {
  refreshToken: string;
}

export interface LogoutRequest {
  refreshToken: string;
}
