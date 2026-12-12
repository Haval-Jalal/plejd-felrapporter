// Inloggning (US-1.1). Fel e-post/lösenord ger samma neutrala felruta.

import { useState } from 'react';
import type { FormEvent } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../auth/useAuth';
import { startvagForRoll } from '../routes/startvag';
import { ApiError } from '../api/client';

export function LoginPage() {
  const { loggaIn } = useAuth();
  const navigate = useNavigate();

  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [fel, setFel] = useState<string | null>(null);
  const [skickar, setSkickar] = useState(false);

  async function hanteraSubmit(e: FormEvent) {
    e.preventDefault();
    setFel(null);
    setSkickar(true);
    try {
      const roll = await loggaIn(email, password);
      navigate(startvagForRoll(roll), { replace: true });
    } catch (err) {
      setFel(
        err instanceof ApiError && err.status === 401
          ? 'Fel e-post eller lösenord.'
          : 'Något gick fel vid inloggningen. Försök igen.',
      );
    } finally {
      setSkickar(false);
    }
  }

  return (
    <div className="login">
      <div className="login__kort">
        <h1 className="login__titel">Plejd</h1>
        <p className="login__undertitel">Felrapportering</p>

        <form onSubmit={hanteraSubmit} noValidate>
          <label className="falt">
            <span>E-post</span>
            <input
              type="email"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              autoComplete="username"
              required
            />
          </label>

          <label className="falt">
            <span>Lösenord</span>
            <input
              type="password"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
              autoComplete="current-password"
              required
            />
          </label>

          {fel && <p className="felruta" role="alert">{fel}</p>}

          <button type="submit" className="btn btn--primar" disabled={skickar}>
            {skickar ? 'Loggar in…' : 'Logga in'}
          </button>
        </form>
      </div>
    </div>
  );
}
