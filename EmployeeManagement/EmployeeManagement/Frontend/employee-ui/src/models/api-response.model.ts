// Generic API response structure from backend
export interface ApiResponse<T> {
  status: 'success' | 'error';
  message: string;
  data: T;
}
