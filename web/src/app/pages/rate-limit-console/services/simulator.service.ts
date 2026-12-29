import { HttpClient, HttpErrorResponse, HttpHeaders, HttpResponse } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, catchError, concatMap, from, map, of, reduce } from 'rxjs';
import { GATEWAY_BASE_URL } from '../../../core/config/gateway-url.token';
import {
  SimulatorAttempt,
  SimulatorCommand,
  SimulatorSummary,
} from '../models/simulator.models';

@Injectable({ providedIn: 'root' })
export class SimulatorService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = inject(GATEWAY_BASE_URL);

  run(command: SimulatorCommand): Observable<SimulatorSummary> {
    const indexes = Array.from({ length: command.count }, (_, index) => index + 1);
    return from(indexes).pipe(
      concatMap((index) => this.send(command, index)),
      reduce((attempts, attempt) => [...attempts, attempt], [] as SimulatorAttempt[]),
      map((attempts) => this.toSummary(attempts)),
    );
  }

  private send(command: SimulatorCommand, index: number): Observable<SimulatorAttempt> {
    const headers = new HttpHeaders({ 'X-Api-Key': command.apiKey });
    return this.http
      .get(`${this.baseUrl}${command.path}`, { headers, observe: 'response' })
      .pipe(
        map((response) => this.fromSuccess(index, response)),
        catchError((error: HttpErrorResponse) => of(this.fromError(index, error))),
      );
  }

  private fromSuccess(index: number, response: HttpResponse<unknown>): SimulatorAttempt {
    return {
      index,
      status: response.status,
      allowed: response.status < 400,
      failOpen: response.headers.get('X-RateLimit-Fail-Open') === 'true',
      limit: response.headers.get('X-RateLimit-Limit'),
      remaining: response.headers.get('X-RateLimit-Remaining'),
      reset: response.headers.get('X-RateLimit-Reset'),
      retryAfter: response.headers.get('Retry-After'),
    };
  }

  private fromError(index: number, error: HttpErrorResponse): SimulatorAttempt {
    return {
      index,
      status: error.status,
      allowed: false,
      failOpen: error.headers.get('X-RateLimit-Fail-Open') === 'true',
      limit: error.headers.get('X-RateLimit-Limit'),
      remaining: error.headers.get('X-RateLimit-Remaining'),
      reset: error.headers.get('X-RateLimit-Reset'),
      retryAfter: error.headers.get('Retry-After'),
    };
  }

  private toSummary(attempts: SimulatorAttempt[]): SimulatorSummary {
    return {
      attempts,
      allowed: attempts.filter((attempt) => attempt.allowed && !attempt.failOpen).length,
      rejected: attempts.filter((attempt) => attempt.status === 429).length,
      failOpen: attempts.filter((attempt) => attempt.failOpen).length,
    };
  }
}
