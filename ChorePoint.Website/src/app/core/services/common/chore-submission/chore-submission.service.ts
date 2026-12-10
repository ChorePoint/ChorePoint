import { HttpClient } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { of, tap } from 'rxjs';
import { throwError } from 'rxjs/internal/observable/throwError';
import { catchError } from 'rxjs/internal/operators/catchError';
import { map } from 'rxjs/internal/operators/map';
import { ApiGetResponse } from '../dtos/response';
import { ChoreSubmission } from '../../../types/dtos/parent/chore-submission';

@Injectable({ providedIn: 'root' })
export class CommonChoreSubmissionService {
  private http = inject(HttpClient);

  private baseUrl = '/api/chore/submissions';

  private _choreSubmissions = signal<ChoreSubmission[]>([]);
  readonly choreSubmissions = this._choreSubmissions.asReadonly();

  constructor() {
    this.refresh();
  }

  refresh() {
    this.getByKid$().subscribe({
      next: (chores) => this._choreSubmissions.set(chores),
      error: (err) => console.error('Failed to load chore submissions', err),
    });
  }

  getByKid$(pending = false) {
    return this.http
      .get<ApiGetResponse<ChoreSubmission[]>>(`${this.baseUrl}/kid?pending=${pending}`)
      .pipe(
        map((res) => res.data),
        catchError((err) => (err.status === 404 ? of([]) : throwError(() => err))),
      );
  }

  completeChore(choreId: number) {
    return this.http.post<ApiGetResponse<string>>(`${this.baseUrl}/complete/${choreId}`, {}).pipe(
      tap(() => this.refresh()),
      map((res) => res.data),
      catchError((err) => (err.status === 400 ? of() : throwError(() => err))),
    );
  }
}
