import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import 'vitest/config'

export default defineConfig({
  plugins: [react()],
  css: { 
    postcss: './postcss.config.js',
  },
  server: {
    port: 8080,
   
    hmr: {
      host: 'localhost',
      protocol: 'ws', 
    },
  },
  test: {
    globals: true,
    environment: 'jsdom',
    environmentOptions: {
      resources: 'usable',
    },
  },
})
