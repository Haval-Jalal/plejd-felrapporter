import { Platshallare } from '../../components/Platshallare';

export function SupportStart() {
  return (
    <Platshallare
      titel="Support · Kö"
      stories={[
        'US-3.1 – Kö med öppna ärenden (äldsta först)',
        'US-3.2 – Driva ärende (status)',
        'US-3.3 – Meddelande till elektriker',
        'US-3.5 – Peka ut felande produkt',
        'US-3.4 – Avsluta med utfall',
      ]}
    />
  );
}
