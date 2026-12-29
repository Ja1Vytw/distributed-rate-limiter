export type RateLimitAlgorithmName = 'TokenBucket' | 'SlidingWindow';

export interface PolicyDto {
  id: string;
  clientId: string;
  routePattern: string;
  algorithm: RateLimitAlgorithmName;
  limit: number;
  windowSeconds: number;
}

export interface UpdatePolicyRequest {
  clientId: string;
  routePattern: string;
  algorithm: RateLimitAlgorithmName;
  limit: number;
  windowSeconds: number;
}

export interface PolicyErrorResponse {
  error: string;
}
