// Auth-anrop mot API:t (US-1.1).

import { api } from './client';
import type { InloggadAnvandare, LoginSvar } from './types';

export function login(email: string, password: string): Promise<LoginSvar> {
  return api.post<LoginSvar>('/api/auth/login', { email, password }, /* utanAuth */ true);
}

export function hamtaMig(): Promise<InloggadAnvandare> {
  return api.get<InloggadAnvandare>('/api/me');
}
