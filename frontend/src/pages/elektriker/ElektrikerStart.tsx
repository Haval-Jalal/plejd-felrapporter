import { Platshallare } from '../../components/Platshallare';

export function ElektrikerStart() {
  return (
    <Platshallare
      titel="Elektriker · Rapporter"
      stories={[
        'US-2.3 – Lista företagets rapporter',
        'US-2.1 – Skapa installation',
        'US-2.2 – Skapa felrapport',
        'US-2.4/2.5 – Rapportdetalj med tråd och svar',
      ]}
    />
  );
}
