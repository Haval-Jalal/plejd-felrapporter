// Kvalitetsavdelningens statistik: sparade återbesök (US-4.2) och återkommande
// produkter per modell + firmware över alla företag (US-4.1).

import { useEffect, useState } from 'react';
import { hamtaProduktStatistik, hamtaSparadeAterbesok } from '../../api/statistik';
import type { ProduktStatistik } from '../../api/types';
import { ApiError } from '../../api/client';

export function KvalitetStatistikPage() {
  const [sparade, setSparade] = useState<number | null>(null);
  const [produkter, setProdukter] = useState<ProduktStatistik[] | null>(null);
  const [fel, setFel] = useState<string | null>(null);

  useEffect(() => {
    let aktiv = true;
    Promise.all([hamtaSparadeAterbesok(), hamtaProduktStatistik()])
      .then(([s, p]) => {
        if (!aktiv) return;
        setSparade(s.antal);
        setProdukter(p);
      })
      .catch((err) => {
        if (!aktiv) return;
        setFel(
          err instanceof ApiError
            ? `Kunde inte hämta statistiken (${err.status}).`
            : 'Kunde inte hämta statistiken.',
        );
      });
    return () => {
      aktiv = false;
    };
  }, []);

  // Störst antal används för att skala staplarna.
  const maxAntal = produkter?.reduce((m, p) => Math.max(m, p.antal), 0) ?? 0;

  return (
    <section>
      <h1>Statistik</h1>
      <p className="status">Över alla företag.</p>

      {fel && <p className="felruta" role="alert">{fel}</p>}

      {!fel && (sparade === null || produkter === null) && (
        <p className="status">Laddar…</p>
      )}

      {sparade !== null && (
        <div className="nyckeltal">
          <div className="nyckeltal__varde">{sparade}</div>
          <div className="nyckeltal__etikett">
            Sparade återbesök
            <span className="nyckeltal__not">Ärenden lösta på distans</span>
          </div>
        </div>
      )}

      {produkter !== null && (
        <>
          <h2>Återkommande produkter</h2>
          {produkter.length === 0 ? (
            <p className="status">Ingen produktstatistik ännu.</p>
          ) : (
            <table className="tabell">
              <thead>
                <tr>
                  <th>Modell</th>
                  <th>Firmware</th>
                  <th>Antal rapporter</th>
                </tr>
              </thead>
              <tbody>
                {produkter.map((p) => (
                  <tr key={`${p.modell}·${p.firmware}`}>
                    <td>{p.modell}</td>
                    <td>{p.firmware}</td>
                    <td>
                      <div className="stapel">
                        <div
                          className="stapel__fyllnad"
                          style={{ width: `${maxAntal > 0 ? (p.antal / maxAntal) * 100 : 0}%` }}
                        />
                        <span className="stapel__tal">{p.antal}</span>
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}
        </>
      )}
    </section>
  );
}
