// Elektrikerns rapportlista (US-2.3): hela företagets rapporter med status och ålder.

import { useEffect, useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { listaRapporter } from '../../api/rapporter';
import type { Rapport } from '../../api/types';
import { ApiError } from '../../api/client';
import { alder, statusEtikett } from '../../lib/format';

export function RapportListaPage() {
  const navigate = useNavigate();
  const [rapporter, setRapporter] = useState<Rapport[] | null>(null);
  const [fel, setFel] = useState<string | null>(null);

  useEffect(() => {
    let aktiv = true;
    listaRapporter()
      .then((data) => aktiv && setRapporter(data))
      .catch((err) => {
        if (!aktiv) return;
        setFel(
          err instanceof ApiError
            ? `Kunde inte hämta rapporter (${err.status}).`
            : 'Kunde inte hämta rapporter.',
        );
      });
    return () => {
      aktiv = false;
    };
  }, []);

  return (
    <section>
      <div className="sidhuvud">
        <h1>Rapporter</h1>
        <div className="sidhuvud__knappar">
          <Link to="/elektriker/installationer/ny" className="btn btn--sekundar">
            + Ny installation
          </Link>
          <Link to="/elektriker/rapporter/ny" className="btn btn--primar">
            + Ny rapport
          </Link>
        </div>
      </div>
      <p className="status">Hela företagets felrapporter.</p>

      {fel && <p className="felruta" role="alert">{fel}</p>}

      {!fel && rapporter === null && <p className="status">Laddar…</p>}

      {rapporter !== null && rapporter.length === 0 && (
        <p className="status">Inga rapporter ännu.</p>
      )}

      {rapporter !== null && rapporter.length > 0 && (
        <table className="tabell">
          <thead>
            <tr>
              <th>#</th>
              <th>Installation</th>
              <th>Status</th>
              <th>Slutkund</th>
              <th>Ålder</th>
            </tr>
          </thead>
          <tbody>
            {rapporter.map((r) => {
              const oppna = () => navigate(`/elektriker/rapporter/${r.id}`);
              return (
              <tr
                key={r.id}
                className="tabell__rad--klickbar"
                onClick={oppna}
                tabIndex={0}
                onKeyDown={(e) => {
                  if (e.key === 'Enter' || e.key === ' ') {
                    e.preventDefault();
                    oppna();
                  }
                }}
              >
                <td>{r.id}</td>
                <td>{r.installationAlias}</td>
                <td>
                  <span className={`badge badge--${r.status.toLowerCase()}`}>
                    {statusEtikett(r.status, /* forElektriker */ true)}
                  </span>
                </td>
                <td>{r.slutkundPaverkad ? '⚠ Påverkad' : '–'}</td>
                <td>{alder(r.skapad)}</td>
              </tr>
              );
            })}
          </tbody>
        </table>
      )}
    </section>
  );
}
