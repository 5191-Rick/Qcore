import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import 'vitest/config'

// eslint-disable-next-line @typescript-eslint/ban-ts-comment
// @ts-ignore
export default defineConfig(({_command, mode}) => {
  const config = {
    plugins: [react()],
    css: { 
      postcss: './postcss.config.js',
    },
    server: {
      port: 8082,
    
      hmr: {
        host: 'localhost',
        protocol: 'ws', 
      },
    },
    build: {
      outDir: (mode == "production")  ? 'dist/PROD' : 'dist/UAT'
    },
    test: {
      globals: true,
      environment: 'jsdom',
      environmentOptions: {
        resources: 'usable',
      },
    },
  }

  return config;
})
