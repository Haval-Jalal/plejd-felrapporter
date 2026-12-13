// Rapportdetalj med meddelandetråd (US-2.4) och svar till support (US-2.5).
// När elektrikern svarar på en rapport i "Väntar på elektriker" återgår den till Hanteras.

import { useCallback, useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import { hamtaRapport, skickaMeddelande } from '../../api/rapporter';
import type { RapportDetalj } from '../../api/types';
import { ApiError } from '../../api/client';
import { statusEtikett, tidpunkt, utfallEtikett } from '../../lib/format';

export function RapportDetaljPage() {
  const { id } = useParams<{ id: string }>();
  const rapportId = Number(id);

  const [rapport, setRapport] = useState<RapportDetalj | null>(null);
  const [laddningsfel, setLaddningsfel] = useState<string | null>(null);

  const [svar, setSvar] = useState('');
  const [skickar, setSkickar] = useState(false);
  const [svarsfel, setSvarsfel] = useState<string | null>(null);

  const ladda = useCallback(async () => {
    try {
      const data = await hamtaRapport(rapportId);
      setRapport(data);
    } catch (err) {
      setLaddningsfel(
        err instanceof ApiError && err.status === 404
          ? 'Rapporten hittades inte.'
          : 'Kunde inte hämta rapporten.',
      );
    }
  }, [rapportId]);

  useEffect(() => {
    void ladda();
  }, [ladda]);

  async function skicka(e: React.FormEvent) {
    e.preventDefault();
    setSvarsfel(null);

    if (svar.trim() === '') {
      setSvarsfel('Skriv ett svar.');
      return;
    }

    setSkickar(true);
    try {
      await skickaMeddelande(rapportId, svar.trim());
      setSvar('');
      await ladda(); // Ladda om: nytt meddelande syns och status kan ha gått till Hanteras.
    } catch (err) {
      setSvarsfel(
        err instanceof ApiError
          ? `Kunde inte skicka svaret (${err.status}): ${err.message}`
          : 'Kunde inte skicka svaret.',
      );
    } finally {
      setSkickar(false);
    }
  }

  if (laddningsfel) {
    return (
      <section>
        <div className="sidhuvud">
          <h1>Rapport</h1>
          <Link to="/elektriker" className="btn btn--sekundar">
            Tillbaka
          </Link>
        </div>
        <p className="felruta" role="alert">{laddningsfel}</p>
      </section>
    );
  }

  if (rapport === null) {
    return <p className="status">Laddar…</p>;
  }

  const avslutad = rapport.status === 'Avslutad';
  const vantarPaMig = rapport.status === 'VantarPaElektriker';

  return (
    <section>
      <div className="sidhuvud">
        <h1>Rapport #{rapport.id}</h1>
        <Link to="/elektriker" className="btn btn--sekundar">
          Tillbaka
        </Link>
      </div>

      <dl className="meta">
        <div>
          <dt>Installation</dt>
          <dd>
            {rapport.installationAlias} ({rapport.referensnummer})
          </dd>
        </div>
        <div>
          <dt>Status</dt>
          <dd>
            <span className={`badge badge--${rapport.status.toLowerCase()}`}>
              {statusEtikett(rapport.status, /* forElektriker */ true)}
            </span>
          </dd>
        </div>
        <div>
          <dt>Slutkund</dt>
          <dd>{rapport.slutkundPaverkad ? '⚠ Påverkad' : 'Ej påverkad'}</dd>
        </div>
        {rapport.utfall && (
          <div>
            <dt>Utfall</dt>
            <dd>{utfallEtikett(rapport.utfall)}</dd>
          </div>
        )}
      </dl>

      <h2>Felbeskrivning</h2>
      <p className="beskrivning">{rapport.beskrivning}</p>

      <h2>Utpekade produkter</h2>
      {rapport.produkter.length === 0 ? (
        <p className="status">Supporten har inte pekat ut någon produkt ännu.</p>
      ) : (
        <ul className="produktlista">
          {rapport.produkter.map((p) => (
            <li key={p.installationProduktId}>
              {p.modell} · firmware {p.firmware}
            </li>
          ))}
        </ul>
      )}

      <h2>Meddelanden</h2>
      {rapport.meddelanden.length === 0 ? (
        <p className="status">Inga meddelanden ännu.</p>
      ) : (
        <ul className="trad">
          {rapport.meddelanden.map((m) => (
            <li key={m.id} className="trad__inlagg">
              <div className="trad__huvud">
                <span className="trad__forfattare">{m.forfattareEpost ?? 'Okänd'}</span>
                <span className="trad__tid">{tidpunkt(m.skapad)}</span>
              </div>
              <p className="trad__text">{m.text}</p>
            </li>
          ))}
        </ul>
      )}

      {avslutad ? (
        <p className="status">Rapporten är avslutad och kan inte besvaras.</p>
      ) : (
        <form className="svarsform" onSubmit={skicka} noValidate>
          <h2>Svara support</h2>
          {vantarPaMig && (
            <p className="status">Support väntar på ditt svar.</p>
          )}
          <textarea
            value={svar}
            maxLength={2000}
            rows={4}
            onChange={(e) => setSvar(e.target.value)}
            placeholder="Skriv ett svar till support…"
          />
          {svarsfel && <p className="felruta" role="alert">{svarsfel}</p>}
          <div className="formular__knappar">
            <button type="submit" className="btn btn--primar" disabled={skickar}>
              {skickar ? 'Skickar…' : 'Skicka svar'}
            </button>
          </div>
        </form>
      )}
    </section>
  );
}
