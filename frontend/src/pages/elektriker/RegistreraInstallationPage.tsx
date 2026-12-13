// Registrera installation (US-2.1): alias, byggnadstyp, yta och minst en produkt (modell + firmware).

import { useEffect, useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { listaProdukter } from '../../api/produkter';
import { skapaInstallation } from '../../api/installationer';
import type { Produkt } from '../../api/types';
import { ApiError } from '../../api/client';

interface ProduktRad {
  produktId: string; // "" = inget valt ännu
  firmware: string;
}

function tomRad(): ProduktRad {
  return { produktId: '', firmware: '' };
}

export function RegistreraInstallationPage() {
  const navigate = useNavigate();

  const [katalog, setKatalog] = useState<Produkt[] | null>(null);
  const [katalogfel, setKatalogfel] = useState<string | null>(null);

  const [alias, setAlias] = useState('');
  const [byggnadstyp, setByggnadstyp] = useState('');
  const [ungefarligYta, setUngefarligYta] = useState('');
  const [rader, setRader] = useState<ProduktRad[]>([tomRad()]);

  const [fel, setFel] = useState<string | null>(null);
  const [sparar, setSparar] = useState(false);

  useEffect(() => {
    let aktiv = true;
    listaProdukter()
      .then((data) => aktiv && setKatalog(data))
      .catch(() => aktiv && setKatalogfel('Kunde inte hämta produktkatalogen.'));
    return () => {
      aktiv = false;
    };
  }, []);

  function uppdateraRad(index: number, delta: Partial<ProduktRad>) {
    setRader((nuvarande) =>
      nuvarande.map((rad, i) => (i === index ? { ...rad, ...delta } : rad)),
    );
  }

  function laggTillRad() {
    setRader((nuvarande) => [...nuvarande, tomRad()]);
  }

  function taBortRad(index: number) {
    setRader((nuvarande) => nuvarande.filter((_, i) => i !== index));
  }

  async function skicka(e: React.FormEvent) {
    e.preventDefault();
    setFel(null);

    // En rad räknas som ifylld när både produkt och firmware är angivna.
    const produkter = rader.filter((r) => r.produktId !== '' && r.firmware.trim() !== '');

    if (alias.trim() === '') {
      setFel('Ange ett alias för installationen.');
      return;
    }
    if (byggnadstyp.trim() === '') {
      setFel('Ange byggnadstyp.');
      return;
    }
    const yta = Number(ungefarligYta);
    if (!Number.isInteger(yta) || yta < 1) {
      setFel('Ange en ungefärlig yta (heltal, minst 1 m²).');
      return;
    }
    if (produkter.length === 0) {
      setFel('Lägg till minst en produkt med modell och firmware.');
      return;
    }

    setSparar(true);
    try {
      await skapaInstallation({
        alias: alias.trim(),
        byggnadstyp: byggnadstyp.trim(),
        ungefarligYta: yta,
        produkter: produkter.map((r) => ({
          produktId: Number(r.produktId),
          firmware: r.firmware.trim(),
        })),
      });
      navigate('/elektriker');
    } catch (err) {
      setFel(
        err instanceof ApiError
          ? `Kunde inte spara installationen (${err.status}): ${err.message}`
          : 'Kunde inte spara installationen.',
      );
      setSparar(false);
    }
  }

  return (
    <section>
      <div className="sidhuvud">
        <h1>Ny installation</h1>
        <Link to="/elektriker" className="btn btn--sekundar">
          Tillbaka
        </Link>
      </div>

      {katalogfel && <p className="felruta" role="alert">{katalogfel}</p>}

      <form className="formular" onSubmit={skicka} noValidate>
        <label className="falt">
          <span>Alias</span>
          <input
            type="text"
            value={alias}
            maxLength={100}
            onChange={(e) => setAlias(e.target.value)}
            placeholder="t.ex. Villa Ekbacken"
          />
        </label>

        <label className="falt">
          <span>Byggnadstyp</span>
          <input
            type="text"
            value={byggnadstyp}
            maxLength={60}
            onChange={(e) => setByggnadstyp(e.target.value)}
            placeholder="t.ex. Villa"
          />
        </label>

        <label className="falt">
          <span>Ungefärlig yta (m²)</span>
          <input
            type="number"
            value={ungefarligYta}
            min={1}
            max={100000}
            onChange={(e) => setUngefarligYta(e.target.value)}
            placeholder="t.ex. 140"
          />
        </label>

        <fieldset className="produktfalt">
          <legend>Produkter (minst en)</legend>
          {rader.map((rad, i) => (
            <div className="produktrad" key={i}>
              <select
                value={rad.produktId}
                onChange={(e) => uppdateraRad(i, { produktId: e.target.value })}
                disabled={katalog === null}
              >
                <option value="">Välj modell…</option>
                {(katalog ?? []).map((p) => (
                  <option key={p.id} value={String(p.id)}>
                    {p.modell}
                  </option>
                ))}
              </select>
              <input
                type="text"
                value={rad.firmware}
                maxLength={40}
                onChange={(e) => uppdateraRad(i, { firmware: e.target.value })}
                placeholder="Firmware, t.ex. 1.2.3"
              />
              {rader.length > 1 && (
                <button
                  type="button"
                  className="btn btn--sekundar"
                  onClick={() => taBortRad(i)}
                  aria-label="Ta bort produkt"
                >
                  Ta bort
                </button>
              )}
            </div>
          ))}
          <button type="button" className="btn btn--sekundar" onClick={laggTillRad}>
            + Lägg till produkt
          </button>
        </fieldset>

        {fel && <p className="felruta" role="alert">{fel}</p>}

        <div className="formular__knappar">
          <button type="submit" className="btn btn--primar" disabled={sparar}>
            {sparar ? 'Sparar…' : 'Spara installation'}
          </button>
        </div>
      </form>
    </section>
  );
}
