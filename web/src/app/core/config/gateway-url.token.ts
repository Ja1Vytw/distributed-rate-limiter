import { InjectionToken } from '@angular/core';

export const GATEWAY_BASE_URL = new InjectionToken<string>('GATEWAY_BASE_URL', {
  factory: () => 'http://localhost:5080',
});
