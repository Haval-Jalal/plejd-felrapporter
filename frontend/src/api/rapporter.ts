// Anrop mot felrapport-endpointarna.

import { api } from './client';
import type { FelStatus, Rapport } from './types';

/** Listar rapporter. Elektriker får sitt eget företags rapporter (US-2.3); valfritt statusfilter. */
export function listaRapporter(status?: FelStatus): Promise<Rapport[]> {
  const query = status ? `?status=${encodeURIComponent(status)}` : '';
  return api.get<Rapport[]>(`/api/reports${query}`);
}
