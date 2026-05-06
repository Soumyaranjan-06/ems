import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { CheckInOut, CheckInRequest } from '../models/checkinout.model';
import { ApiResponse } from '../models/api-response.model';
import { environment } from '../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class CheckInOutService {
  private apiUrl = `${environment.apiUrl}/checkinout`;

  constructor(private http: HttpClient) {}

  // Check in
  checkIn(workLocation: 'In Office' | 'Work From Home'): Observable<CheckInOut> {
    return this.http.post<ApiResponse<CheckInOut>>(`${this.apiUrl}/checkin`, {
      workLocation
    }).pipe(
      map(response => response.data)
    );
  }

  // Check out
  checkOut(): Observable<CheckInOut> {
    return this.http.post<ApiResponse<CheckInOut>>(`${this.apiUrl}/checkout`, {}).pipe(
      map(response => response.data)
    );
  }

  // Get today's status (returns all sessions for today)
  getTodayStatus(): Observable<CheckInOut[]> {
    return this.http.get<ApiResponse<CheckInOut | CheckInOut[]>>(`${this.apiUrl}/today`).pipe(
      map(response => {
        // Handle both single object and array responses
        if (Array.isArray(response.data)) {
          return response.data;
        } else if (response.data) {
          return [response.data];
        } else {
          return [];
        }
      })
    );
  }

  // Get today's summary (cumulative hours and current status)
  getTodaySummary(): Observable<any> {
    return this.http.get<ApiResponse<any>>(`${this.apiUrl}/today/summary`).pipe(
      map(response => response.data)
    );
  }

  // Get attendance history
  getHistory(fromDate?: string, toDate?: string): Observable<CheckInOut[]> {
    let url = `${this.apiUrl}/history`;
    const params = new URLSearchParams();
    
    if (fromDate) params.append('fromDate', fromDate);
    if (toDate) params.append('toDate', toDate);
    
    if (params.toString()) {
      url += `?${params.toString()}`;
    }
    
    return this.http.get<ApiResponse<CheckInOut[]>>(url).pipe(
      map(response => response.data)
    );
  }

  // Get team status (Manager/Admin only)
  // For Managers: Returns reportees' check-ins
  // For Associates: Use getTeamStatusForAssociates instead
  getTeamStatus(date?: string): Observable<CheckInOut[]> {
    const url = date 
      ? `${this.apiUrl}/team?date=${date}`
      : `${this.apiUrl}/team`;
    
    console.log('🌐 Fetching team status from:', url);
    
    return this.http.get<ApiResponse<CheckInOut[]>>(url).pipe(
      map(response => {
        console.log('📥 Team status response:', response);
        
        // Handle both array and single object responses
        if (response.data) {
          if (Array.isArray(response.data)) {
            console.log('✅ Received array with', response.data.length, 'sessions');
            return response.data;
          } else {
            console.log('⚠️ Received single object, wrapping in array');
            return [response.data];
          }
        } else {
          console.log('⚠️ No data in response');
          return [];
        }
      })
    );
  }

  // Get all today's check-ins (multiple sessions)
  getAllTodaySessions(): Observable<any> {
    return this.http.get<ApiResponse<any>>(`${this.apiUrl}/today/all`).pipe(
      map(response => response.data)
    );
  }

  // Helper: Check if today is a weekday
  isWeekday(): boolean {
    const today = new Date().getDay();
    return today >= 1 && today <= 5; // Monday = 1, Friday = 5
  }

  // Helper: Get day name
  getDayName(): string {
    const days = ['Sunday', 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday'];
    return days[new Date().getDay()];
  }
}
