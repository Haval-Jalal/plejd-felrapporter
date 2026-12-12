// Gemensam ram för inloggade vyer: topprad med roll/företag och utloggning.

import type { ReactNode } from 'react';
import { useAuth } from '../auth/useAuth';

export function Layout({ children }: { children: ReactNode }) {
  const { anvandare, loggaUt } = useAuth();

  return (
    <div className="app">
      <header className="topbar">
        <div className="topbar__brand">
          <strong>Plejd</strong> · Felrapportering
        </div>
        {anvandare && (
          <div className="topbar__user">
            <span className="topbar__roll">{anvandare.roll}</span>
            <span className="topbar__epost">{anvandare.email}</span>
            <button type="button" className="btn btn--sekundar" onClick={loggaUt}>
              Logga ut
            </button>
          </div>
        )}
      </header>
      <main className="innehall">{children}</main>
    </div>
  );
}
