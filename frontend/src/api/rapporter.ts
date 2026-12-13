// Anrop mot felrapport-endpointarna.

import { api } from './client';
import type { FelStatus, Meddelande, NyRapport, Rapport, RapportDetalj } from './types';

/** Listar rapporter. Elektriker får sitt eget företags rapporter (US-2.3); valfritt statusfilter. */
export function listaRapporter(status?: FelStatus): Promise<Rapport[]> {
  const query = status ? `?status=${encodeURIComponent(status)}` : '';
  return api.get<Rapport[]>(`/api/reports${query}`);
}

/** Skapar en felrapport på en av företagets installationer (US-2.2). Rapporten får status Ny. */
export function skapaRapport(input: NyRapport): Promise<Rapport> {
  return api.post<Rapport>('/api/reports', input);
}

/** Hämtar en rapport med tråd, utpekade produkter och utfall (US-2.4). */
export function hamtaRapport(id: number): Promise<RapportDetalj> {
  return api.get<RapportDetalj>(`/api/reports/${id}`);
}

/** Lägger till ett meddelande i tråden (US-2.5). Elektrikersvar återför status till Hanteras. */
export function skickaMeddelande(id: number, text: string): Promise<Meddelande> {
  return api.post<Meddelande>(`/api/reports/${id}/messages`, { text });
}
