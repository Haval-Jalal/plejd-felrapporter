// Små formatteringshjälpare för vyerna.

import type { FelStatus, Utfall } from '../api/types';

/** Ålder i hela dagar sedan ett ISO-datum, t.ex. "idag", "1 dag", "4 dgr". */
export function alder(isoDatum: string): string {
  const dagar = Math.floor((Date.now() - new Date(isoDatum).getTime()) / 86_400_000);
  if (dagar <= 0) return 'idag';
  if (dagar === 1) return '1 dag';
  return `${dagar} dgr`;
}

/** Läsbar statusetikett. Ur elektrikerns perspektiv blir "Väntar på elektriker" → "Väntar på dig". */
export function statusEtikett(status: FelStatus, forElektriker = false): string {
  switch (status) {
    case 'Ny':
      return 'Ny';
    case 'Hanteras':
      return 'Hanteras';
    case 'VantarPaElektriker':
      return forElektriker ? 'Väntar på dig' : 'Väntar på elektriker';
    case 'Avslutad':
      return 'Avslutad';
  }
}

/** Datum och tid för ett meddelande, t.ex. "2026-12-13 14:05". */
export function tidpunkt(isoDatum: string): string {
  const d = new Date(isoDatum);
  const pad = (n: number) => String(n).padStart(2, '0');
  return (
    `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())} ` +
    `${pad(d.getHours())}:${pad(d.getMinutes())}`
  );
}

/** Läsbar etikett för utfall (US-3.4). */
export function utfallEtikett(utfall: Utfall): string {
  switch (utfall) {
    case 'LostPaDistans':
      return 'Löst på distans';
    case 'Produktbyte':
      return 'Produktbyte';
    case 'AterbesokKravdes':
      return 'Återbesök krävdes';
  }
}
