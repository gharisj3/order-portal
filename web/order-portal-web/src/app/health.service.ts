import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { catchError, map, of } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class HealthService {
  private readonly http = inject(HttpClient);

  checkHealth() {
    return this.http.get<{ status: string }>('/api/health').pipe(
      map(() => true),
      catchError(() => of(false))
    );
  }
}
