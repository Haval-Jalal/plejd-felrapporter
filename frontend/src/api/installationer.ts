// Anrop mot installations-endpointarna.

import { api } from './client';
import type { Installation, NyInstallation } from './types';

/** Registrerar en installation för elektrikerns företag (US-2.1). Företaget härleds i backend. */
export function skapaInstallation(input: NyInstallation): Promise<Installation> {
  return api.post<Installation>('/api/installations', input);
}

/** Listar elektrikerns företags installationer (US-2.2), för val vid felrapportering. */
export function listaInstallationer(): Promise<Installation[]> {
  return api.get<Installation[]>('/api/installations');
}
