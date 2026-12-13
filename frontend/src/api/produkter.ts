// Anrop mot produktkatalogen.

import { api } from './client';
import type { Produkt } from './types';

/** Hämtar Plejds produktkatalog (US-2.1), för val vid registrering av installation. */
export function listaProdukter(): Promise<Produkt[]> {
  return api.get<Produkt[]>('/api/products');
}
