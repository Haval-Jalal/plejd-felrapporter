// TypeScript-speglingar av API:ts DTO:er (backend/Plejd.Api/Dtos). Håll i synk med backend.

export type Roll = 'Elektriker' | 'Support' | 'Kvalitet';

export type FelStatus = 'Ny' | 'Hanteras' | 'VantarPaElektriker' | 'Avslutad';

export type Utfall = 'LostPaDistans' | 'Produktbyte' | 'AterbesokKravdes';

// Speglar MeResponse (GET /api/me).
export interface InloggadAnvandare {
  userId: string;
  email: string;
  role: Roll;
  companyId: number | null;
}

// Speglar LoginResponse (POST /api/auth/login).
export interface LoginSvar {
  token: string;
  expiresUtc: string;
  role: Roll;
  email: string;
  companyId: number | null;
}

// Speglar ProduktResponse (GET /api/products) – Plejds produktkatalog.
export interface Produkt {
  id: number;
  modell: string;
  artikelnummer: string;
}

export interface InstallationProdukt {
  id: number;
  produktId: number;
  modell: string;
  firmware: string;
}

// Speglar SkapaInstallationRequest (POST /api/installations).
export interface NyInstallation {
  alias: string;
  byggnadstyp: string;
  ungefarligYta: number;
  produkter: NyInstallationProdukt[];
}

export interface NyInstallationProdukt {
  produktId: number;
  firmware: string;
}

export interface Installation {
  id: number;
  alias: string;
  referensnummer: string;
  byggnadstyp: string;
  ungefarligYta: number;
  foretagId: number;
  produkter: InstallationProdukt[];
}

export interface Rapport {
  id: number;
  installationId: number;
  installationAlias: string;
  beskrivning: string;
  status: FelStatus;
  slutkundPaverkad: boolean;
  skapad: string;
}

// Speglar SkapaRapportRequest (POST /api/reports). Produkt pekas ut av support (US-3.5), inte här.
export interface NyRapport {
  installationId: number;
  beskrivning: string;
  slutkundPaverkad: boolean;
}

export interface RapportProdukt {
  installationProduktId: number;
  modell: string;
  firmware: string;
}

export interface Meddelande {
  id: number;
  forfattareId: string;
  forfattareEpost: string | null;
  text: string;
  skapad: string;
}

export interface RapportDetalj {
  id: number;
  installationId: number;
  installationAlias: string;
  referensnummer: string;
  beskrivning: string;
  status: FelStatus;
  slutkundPaverkad: boolean;
  utfall: Utfall | null;
  skapad: string;
  avslutad: string | null;
  produkter: RapportProdukt[];
  // Installationens produkter som support kan peka ut som felande (US-3.5).
  installationProdukter: RapportProdukt[];
  meddelanden: Meddelande[];
}

export interface ProduktStatistik {
  modell: string;
  firmware: string;
  antal: number;
}

export interface SparadeAterbesok {
  antal: number;
}
