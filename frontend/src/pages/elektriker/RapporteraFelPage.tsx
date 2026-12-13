// Rapportera fel (US-2.2): elektrikern väljer en av företagets installationer, beskriver felet
// och markerar om slutkunden påverkas. Vilken produkt som felar pekar supporten ut (US-3.5).

import { useEffect, useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { listaInstallationer } from '../../api/installationer';
import { skapaRapport } from '../../api/rapporter';
import type { Installation } from '../../api/types';
import { ApiError } from '../../api/client';

export function RapporteraFelPage() {
  const navigate = useNavigate();

  const [installationer, setInstallationer] = useState<Installation[] | null>(null);
  const [laddningsfel, setLaddningsfel] = useState<string | null>(null);

  const [installationId, setInstallationId] = useState('');
  const [beskrivning, setBeskrivning] = useState('');
  const [slutkundPaverkad, setSlutkundPaverkad] = useState(false);

  const [fel, setFel] = useState<string | null>(null);
  const [sparar, setSparar] = useState(false);

  useEffect(() => {
    let aktiv = true;
    listaInstallationer()
      .then((data) => aktiv && setInstallationer(data))
      .catch(() => aktiv && setLaddningsfel('Kunde inte hämta installationer.'));
    return () => {
      aktiv = false;
    };
  }, []);

  async function skicka(e: React.FormEvent) {
    e.preventDefault();
    setFel(null);

    if (installationId === '') {
      setFel('Välj en installation.');
      return;
    }
    if (beskrivning.trim() === '') {
      setFel('Beskriv felet.');
      return;
    }

    setSparar(true);
    try {
      await skapaRapport({
        installationId: Number(installationId),
        beskrivning: beskrivning.trim(),
        slutkundPaverkad,
      });
      navigate('/elektriker');
    } catch (err) {
      setFel(
        err instanceof ApiError
          ? `Kunde inte skapa rapporten (${err.status}): ${err.message}`
          : 'Kunde inte skapa rapporten.',
      );
      setSparar(false);
    }
  }

  const saknarInstallationer = installationer !== null && installationer.length === 0;

  return (
    <section>
      <div className="sidhuvud">
        <h1>Ny rapport</h1>
        <Link to="/elektriker" className="btn btn--sekundar">
          Tillbaka
        </Link>
      </div>

      {laddningsfel && <p className="felruta" role="alert">{laddningsfel}</p>}

      {saknarInstallationer && (
        <p className="status">
          Du har inga installationer ännu.{' '}
          <Link to="/elektriker/installationer/ny">Registrera en installation</Link> först.
        </p>
      )}

      {installationer !== null && installationer.length > 0 && (
        <form className="formular" onSubmit={skicka} noValidate>
          <label className="falt">
            <span>Installation</span>
            <select
              value={installationId}
              onChange={(e) => setInstallationId(e.target.value)}
            >
              <option value="">Välj installation…</option>
              {installationer.map((i) => (
                <option key={i.id} value={String(i.id)}>
                  {i.alias} ({i.referensnummer})
                </option>
              ))}
            </select>
          </label>

          <label className="falt">
            <span>Felbeskrivning</span>
            <textarea
              value={beskrivning}
              maxLength={2000}
              rows={5}
              onChange={(e) => setBeskrivning(e.target.value)}
              placeholder="Beskriv felet så support kan hjälpa till på distans."
            />
          </label>

          <label className="kryss">
            <input
              type="checkbox"
              checked={slutkundPaverkad}
              onChange={(e) => setSlutkundPaverkad(e.target.checked)}
            />
            <span>Slutkunden påverkas av felet</span>
          </label>

          {fel && <p className="felruta" role="alert">{fel}</p>}

          <div className="formular__knappar">
            <button type="submit" className="btn btn--primar" disabled={sparar}>
              {sparar ? 'Skickar…' : 'Skapa rapport'}
            </button>
          </div>
        </form>
      )}
    </section>
  );
}
