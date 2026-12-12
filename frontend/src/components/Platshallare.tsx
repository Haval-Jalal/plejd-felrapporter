// Tillfällig platshållare för vyer som byggs i kommande steg (en vy per PR, likt backend).

interface PlatshallareProps {
  titel: string;
  stories: string[];
}

export function Platshallare({ titel, stories }: PlatshallareProps) {
  return (
    <section className="platshallare">
      <h1>{titel}</h1>
      <p className="status">Vyn byggs i ett kommande steg.</p>
      <ul className="platshallare__stories">
        {stories.map((s) => (
          <li key={s}>{s}</li>
        ))}
      </ul>
    </section>
  );
}
