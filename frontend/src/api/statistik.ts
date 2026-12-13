// Anrop mot kvalitetsstatistiken (US-4.1/US-4.2). Förbehållet kvalitetsavdelningen i backend.

import { api } from './client';
import type { ProduktStatistik, SparadeAterbesok } from './types';

/** Antal felrapporter per produkt (modell + firmware), fallande, över alla företag (US-4.1). */
export function hamtaProduktStatistik(): Promise<ProduktStatistik[]> {
  return api.get<ProduktStatistik[]>('/api/stats/products');
}

/** Antal sparade återbesök = ärenden lösta på distans (US-4.2). */
export function hamtaSparadeAterbesok(): Promise<SparadeAterbesok> {
  return api.get<SparadeAterbesok>('/api/stats/saved-visits');
}
