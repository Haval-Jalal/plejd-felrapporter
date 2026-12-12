// Håller inloggningstillståndet (token + roll) och exponerar login/logout.

import { createContext, useCallback, useEffect, useMemo, useState } from 'react';
import type { ReactNode } from 'react';
import { login as apiLogin, hamtaMig } from '../api/auth';
import { hamtaToken, rensaToken, sparaToken } from '../api/client';
import type { Roll } from '../api/types';

export interface AuthAnvandare {
  email: string;
  roll: Roll;
  foretagId: number | null;
}

export interface AuthContextValue {
  anvandare: AuthAnvandare | null;
  inloggad: boolean;
  laddar: boolean;
  /** Loggar in och returnerar rollen, så anroparen kan dirigera till rätt startvy. */
  loggaIn: (email: string, password: string) => Promise<Roll>;
  loggaUt: () => void;
}

export const AuthContext = createContext<AuthContextValue | undefined>(undefined);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [anvandare, setAnvandare] = useState<AuthAnvandare | null>(null);
  const [laddar, setLaddar] = useState(true);

  // Vid uppstart: har vi en sparad token? Hämta i så fall användaren från /me.
  useEffect(() => {
    const token = hamtaToken();
    if (!token) {
      setLaddar(false);
      return;
    }
    hamtaMig()
      .then((mig) =>
        setAnvandare({ email: mig.email, roll: mig.role, foretagId: mig.companyId }),
      )
      .catch(() => rensaToken())
      .finally(() => setLaddar(false));
  }, []);

  const loggaIn = useCallback(async (email: string, password: string): Promise<Roll> => {
    const svar = await apiLogin(email, password);
    sparaToken(svar.token);
    setAnvandare({ email: svar.email, roll: svar.role, foretagId: svar.companyId });
    return svar.role;
  }, []);

  const loggaUt = useCallback(() => {
    rensaToken();
    setAnvandare(null);
  }, []);

  const value = useMemo<AuthContextValue>(
    () => ({ anvandare, inloggad: anvandare !== null, laddar, loggaIn, loggaUt }),
    [anvandare, laddar, loggaIn, loggaUt],
  );

  return <AuthContext value={value}>{children}</AuthContext>;
}
