import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

// Dev-servern körs på port 5173, som API:ts CORS redan tillåter.
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
  },
});
