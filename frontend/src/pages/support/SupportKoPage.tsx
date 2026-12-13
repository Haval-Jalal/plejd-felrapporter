// Supportens kö (US-3.1): alla företags öppna ärenden, äldsta först, med "slutkund påverkad".
// Ett statusfilter hjälper support att ta rätt ärende först.

import { useEffect, useMemo, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { listaRapporter } from '../../api/rapporter';
import type { FelStatus, Rapport } from '../../api/types';
import { ApiError } from '../../api/client';
import { alder, statusEtikett } from '../../lib/format';

type Filter = 'Oppna' | FelStatus;

const FILTER: { key: Filter; etikett: string }[] = [
  { key: 'Oppna', etikett: 'Öppna' },
  { key: 'Ny', etikett: 'Nya' },
  { key: 'Hanteras', etikett: 'Hanteras' },
  { key: 'VantarPaElektriker', etikett: 'Väntar på elektriker' },
  { key: 'Avslutad', etikett: 'Avslutade' },
];

export function SupportKoPage() {
  const navigate = useNavigate();
  const [rapporter, setRapporter] = useState<Rapport[] | null>(null);
  const [fel, setFel] = useState<string | null>(null);
  const [filter, setFilter] = useState<Filter>('Oppna');

  useEffect(() => {
    let aktiv = true;
    // Hämtar hela kön (äldsta först från backend) och filtrerar i vyn.
    listaRapporter()
      .then((data) => aktiv && setRapporter(data))
      .catch((err) => {
        if (!aktiv) return;
        setFel(
          err instanceof ApiError
            ? `Kunde inte hämta kön (${err.status}).`
            : 'Kunde inte hämta kön.',
        );
      });
    return () => {
      aktiv = false;
    };
  }, []);

  const synliga = useMemo(() => {
    if (rapporter === null) return null;
    if (filter === 'Oppna') return rapporter.filter((r) => r.status !== 'Avslutad');
    return rapporter.filter((r) => r.status === filter);
  }, [rapporter, filter]);

  return (
    <section>
      <h1>Kö</h1>
      <p className="status">Alla företags ärenden, äldsta först.</p>

      <div className="filter" role="group" aria-label="Filtrera på status">
        {FILTER.map((f) => (
          <button
            key={f.key}
            type="button"
            className={`chip${filter === f.key ? ' chip--aktiv' : ''}`}
            aria-pressed={filter === f.key}
            onClick={() => setFilter(f.key)}
          >
            {f.etikett}
          </button>
        ))}
      </div>

      {fel && <p className="felruta" role="alert">{fel}</p>}

      {!fel && synliga === null && <p className="status">Laddar…</p>}

      {synliga !== null && synliga.length === 0 && (
        <p className="status">Inga ärenden att visa.</p>
      )}

      {synliga !== null && synliga.length > 0 && (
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
            {synliga.map((r) => {
              const oppna = () => navigate(`/support/arenden/${r.id}`);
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
                    {statusEtikett(r.status)}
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
