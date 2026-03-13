import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

export default defineConfig({
  plugins: [react()],
  server: {
    // This proxy lets React call the ASP.NET API without CORS headaches.
    proxy: {
      '/api': {
        target: 'http://localhost:5039',
        changeOrigin: true
      }
    }
  }
});
