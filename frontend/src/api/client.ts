// Tunn fetch-wrapper mot Plejd-API:t. Lägger på JWT, tolkar JSON och normaliserar fel.

const BAS_URL = import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5091';

const TOKEN_NYCKEL = 'plejd.token';

export function hamtaToken(): string | null {
  return localStorage.getItem(TOKEN_NYCKEL);
}

export function sparaToken(token: string): void {
  localStorage.setItem(TOKEN_NYCKEL, token);
}

export function rensaToken(): void {
  localStorage.removeItem(TOKEN_NYCKEL);
}

/** Fel från API:t med HTTP-status, så vyer kan skilja på 401/403/404 osv. */
export class ApiError extends Error {
  constructor(
    public readonly status: number,
    message: string,
  ) {
    super(message);
    this.name = 'ApiError';
  }
}

interface RequestOptions {
  method?: string;
  body?: unknown;
  /** Skicka inte med token (t.ex. vid login). */
  utanAuth?: boolean;
}

async function request<T>(sokvag: string, options: RequestOptions = {}): Promise<T> {
  const headers: Record<string, string> = {};

  if (options.body !== undefined) {
    headers['Content-Type'] = 'application/json';
  }

  if (!options.utanAuth) {
    const token = hamtaToken();
    if (token) {
      headers['Authorization'] = `Bearer ${token}`;
    }
  }

  const svar = await fetch(`${BAS_URL}${sokvag}`, {
    method: options.method ?? 'GET',
    headers,
    body: options.body !== undefined ? JSON.stringify(options.body) : undefined,
  });

  if (!svar.ok) {
    throw new ApiError(svar.status, await lasFelmeddelande(svar));
  }

  // 204 eller tom kropp → inget att tolka.
  if (svar.status === 204 || svar.headers.get('content-length') === '0') {
    return undefined as T;
  }

  const text = await svar.text();
  return (text ? JSON.parse(text) : undefined) as T;
}

/** Plockar ut ett vettigt felmeddelande ur ett ProblemDetails-svar. */
async function lasFelmeddelande(svar: Response): Promise<string> {
  try {
    const data = await svar.json();
    return data?.title ?? data?.detail ?? `Fel (${svar.status})`;
  } catch {
    return `Fel (${svar.status})`;
  }
}

export const api = {
  get: <T>(sokvag: string) => request<T>(sokvag),
  post: <T>(sokvag: string, body?: unknown, utanAuth = false) =>
    request<T>(sokvag, { method: 'POST', body, utanAuth }),
  patch: <T>(sokvag: string, body?: unknown) =>
    request<T>(sokvag, { method: 'PATCH', body }),
};
