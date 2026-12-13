// Supportens ärendevy: driva status (US-3.2), meddela elektriker (US-3.3),
// peka ut felande produkt (US-3.5) och avsluta med utfall (US-3.4) – allt på ett ärende.

import { useCallback, useEffect, useState } from 'react';
import { Link, useParams } from 'react-router-dom';
import {
  andraStatus,
  avslutaRapport,
  hamtaRapport,
  pekaUtProdukt,
  skickaMeddelande,
} from '../../api/rapporter';
import type { RapportDetalj, Utfall } from '../../api/types';
import { ApiError } from '../../api/client';
import { statusEtikett, tidpunkt, utfallEtikett } from '../../lib/format';

const UTFALL: { key: Utfall; etikett: string }[] = [
  { key: 'LostPaDistans', etikett: 'Löst på distans' },
  { key: 'Produktbyte', etikett: 'Produktbyte' },
  { key: 'AterbesokKravdes', etikett: 'Återbesök krävdes' },
];

export function SupportArendePage() {
  const { id } = useParams<{ id: string }>();
  const rapportId = Number(id);

  const [rapport, setRapport] = useState<RapportDetalj | null>(null);
  const [laddningsfel, setLaddningsfel] = useState<string | null>(null);
  const [fel, setFel] = useState<string | null>(null);
  const [upptagen, setUpptagen] = useState(false);

  const [svar, setSvar] = useState('');
  const [valdProdukt, setValdProdukt] = useState('');
  const [valtUtfall, setValtUtfall] = useState<Utfall | ''>('');

  const ladda = useCallback(async () => {
    try {
      setRapport(await hamtaRapport(rapportId));
    } catch (err) {
      setLaddningsfel(
        err instanceof ApiError && err.status === 404
          ? 'Ärendet hittades inte.'
          : 'Kunde inte hämta ärendet.',
      );
    }
  }, [rapportId]);

  useEffect(() => {
    void ladda();
  }, [ladda]);

  // Kör en support-åtgärd och ladda om ärendet; fel visas i en gemensam ruta.
  async function kor(atgard: () => Promise<unknown>) {
    setFel(null);
    setUpptagen(true);
    try {
      await atgard();
      await ladda();
    } catch (err) {
      setFel(
        err instanceof ApiError
          ? `Åtgärden misslyckades (${err.status}): ${err.message}`
          : 'Åtgärden misslyckades.',
      );
    } finally {
      setUpptagen(false);
    }
  }

  function skickaMeddelandeHandler(e: React.FormEvent) {
    e.preventDefault();
    if (svar.trim() === '') {
      setFel('Skriv ett meddelande.');
      return;
    }
    void kor(async () => {
      await skickaMeddelande(rapportId, svar.trim());
      setSvar('');
    });
  }

  function pekaUtHandler(e: React.FormEvent) {
    e.preventDefault();
    if (valdProdukt === '') {
      setFel('Välj en produkt att peka ut.');
      return;
    }
    void kor(async () => {
      await pekaUtProdukt(rapportId, Number(valdProdukt));
      setValdProdukt('');
    });
  }

  function avslutaHandler(e: React.FormEvent) {
    e.preventDefault();
    if (valtUtfall === '') {
      setFel('Välj ett utfall för att avsluta.');
      return;
    }
    void kor(() => avslutaRapport(rapportId, valtUtfall));
  }

  if (laddningsfel) {
    return (
      <section>
        <div className="sidhuvud">
          <h1>Ärende</h1>
          <Link to="/support" className="btn btn--sekundar">Tillbaka</Link>
        </div>
        <p className="felruta" role="alert">{laddningsfel}</p>
      </section>
    );
  }

  if (rapport === null) {
    return <p className="status">Laddar…</p>;
  }

  const underHantering =
    rapport.status === 'Hanteras' || rapport.status === 'VantarPaElektriker';
  const kanBorjaHantera = rapport.status === 'Ny' || rapport.status === 'VantarPaElektriker';
  const kanVanta = rapport.status === 'Hanteras';
  const avslutad = rapport.status === 'Avslutad';

  // Produkter som ännu inte är utpekade (kan väljas).
  const utpekadeIds = new Set(rapport.produkter.map((p) => p.installationProduktId));
  const valbaraProdukter = rapport.installationProdukter.filter(
    (p) => !utpekadeIds.has(p.installationProduktId),
  );

  return (
    <section>
      <div className="sidhuvud">
        <h1>Ärende #{rapport.id}</h1>
        <Link to="/support" className="btn btn--sekundar">Tillbaka</Link>
      </div>

      <dl className="meta">
        <div>
          <dt>Installation</dt>
          <dd>{rapport.installationAlias} ({rapport.referensnummer})</dd>
        </div>
        <div>
          <dt>Status</dt>
          <dd>
            <span className={`badge badge--${rapport.status.toLowerCase()}`}>
              {statusEtikett(rapport.status)}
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

      {fel && <p className="felruta" role="alert">{fel}</p>}

      {avslutad ? (
        <p className="status">Ärendet är avslutat.</p>
      ) : (
        <>
          <h2>Status</h2>
          <div className="atgard">
            {kanBorjaHantera && (
              <button type="button" className="btn btn--primar" disabled={upptagen}
                onClick={() => void kor(() => andraStatus(rapportId, 'Hanteras'))}>
                Börja hantera
              </button>
            )}
            {kanVanta && (
              <button type="button" className="btn btn--sekundar" disabled={upptagen}
                onClick={() => void kor(() => andraStatus(rapportId, 'VantarPaElektriker'))}>
                Begär svar (Väntar på elektriker)
              </button>
            )}
            {rapport.status === 'Ny' && (
              <p className="status">
                Börja hantera ärendet för att peka ut produkt, meddela elektrikern eller avsluta.
              </p>
            )}
          </div>
        </>
      )}

      <h2>Felande produkt</h2>
      {rapport.produkter.length === 0 ? (
        <p className="status">Ingen produkt utpekad ännu.</p>
      ) : (
        <ul className="produktlista">
          {rapport.produkter.map((p) => (
            <li key={p.installationProduktId}>{p.modell} · firmware {p.firmware}</li>
          ))}
        </ul>
      )}

      {underHantering && (
        valbaraProdukter.length === 0 ? (
          rapport.installationProdukter.length > 0 && (
            <p className="status">Alla installationens produkter är utpekade.</p>
          )
        ) : (
          <form className="rad-form" onSubmit={pekaUtHandler}>
            <select value={valdProdukt} onChange={(e) => setValdProdukt(e.target.value)}>
              <option value="">Välj produkt att peka ut…</option>
              {valbaraProdukter.map((p) => (
                <option key={p.installationProduktId} value={String(p.installationProduktId)}>
                  {p.modell} (fw {p.firmware})
                </option>
              ))}
            </select>
            <button type="submit" className="btn btn--sekundar" disabled={upptagen}>
              Peka ut
            </button>
          </form>
        )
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

      {underHantering && (
        <form className="svarsform" onSubmit={skickaMeddelandeHandler}>
          <h3>Meddela elektriker</h3>
          <textarea
            value={svar}
            maxLength={2000}
            rows={3}
            onChange={(e) => setSvar(e.target.value)}
            placeholder="Skriv en fråga eller instruktion till elektrikern…"
          />
          <div className="formular__knappar">
            <button type="submit" className="btn btn--primar" disabled={upptagen}>
              Skicka
            </button>
          </div>
        </form>
      )}

      {underHantering && (
        <form className="avslutaform" onSubmit={avslutaHandler}>
          <h2>Avsluta ärende</h2>
          <fieldset className="utfall">
            <legend>Utfall</legend>
            {UTFALL.map((u) => (
              <label key={u.key} className="kryss">
                <input
                  type="radio"
                  name="utfall"
                  value={u.key}
                  checked={valtUtfall === u.key}
                  onChange={() => setValtUtfall(u.key)}
                />
                <span>{u.etikett}</span>
              </label>
            ))}
          </fieldset>
          {valtUtfall === 'Produktbyte' && rapport.produkter.length === 0 && (
            <p className="status">Produktbyte kräver att en felande produkt är utpekad.</p>
          )}
          <div className="formular__knappar">
            <button type="submit" className="btn btn--primar" disabled={upptagen}>
              Avsluta ärende
            </button>
          </div>
        </form>
      )}
    </section>
  );
}
