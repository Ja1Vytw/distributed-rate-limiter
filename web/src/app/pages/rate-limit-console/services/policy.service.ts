import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, catchError, throwError } from 'rxjs';
import { GATEWAY_BASE_URL } from '../../../core/config/gateway-url.token';
import { PolicyDto, PolicyErrorResponse, UpdatePolicyRequest } from '../models/policy.models';

export class PolicyRequestError extends Error {
  constructor(
    message: string,
    readonly status: number,
  ) {
    super(message);
  }
}

@Injectable({ providedIn: 'root' })
export class PolicyService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = inject(GATEWAY_BASE_URL);

  list(): Observable<PolicyDto[]> {
    return this.http
      .get<PolicyDto[]>(`${this.baseUrl}/api/policies`)
      .pipe(catchError((error: HttpErrorResponse) => throwError(() => this.toError(error))));
  }

  update(id: string, request: UpdatePolicyRequest): Observable<PolicyDto> {
    return this.http
      .put<PolicyDto>(`${this.baseUrl}/api/policies/${id}`, request)
      .pipe(catchError((error: HttpErrorResponse) => throwError(() => this.toError(error))));
  }

  private toError(error: HttpErrorResponse): PolicyRequestError {
    if (error.status === 503) {
      return new PolicyRequestError(
        'Redis indisponível. As políticas não podem ser lidas ou alteradas agora.',
        error.status,
      );
    }

    if (error.status === 404) {
      return new PolicyRequestError('Política não encontrada.', error.status);
    }

    const payload = error.error as PolicyErrorResponse | string | null;
    if (payload && typeof payload === 'object' && payload.error) {
      return new PolicyRequestError(payload.error, error.status);
    }

    return new PolicyRequestError('Não foi possível concluir a operação de políticas.', error.status);
  }
}
