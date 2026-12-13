// Anrop mot felrapport-endpointarna.

import { api } from './client';
import type { FelStatus, NyRapport, Rapport } from './types';

/** Listar rapporter. Elektriker får sitt eget företags rapporter (US-2.3); valfritt statusfilter. */
export function listaRapporter(status?: FelStatus): Promise<Rapport[]> {
  const query = status ? `?status=${encodeURIComponent(status)}` : '';
  return api.get<Rapport[]>(`/api/reports${query}`);
}

/** Skapar en felrapport på en av företagets installationer (US-2.2). Rapporten får status Ny. */
export function skapaRapport(input: NyRapport): Promise<Rapport> {
  return api.post<Rapport>('/api/reports', input);
}
