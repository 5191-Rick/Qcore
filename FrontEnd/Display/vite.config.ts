import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// eslint-disable-next-line @typescript-eslint/ban-ts-comment
// @ts-ignore
export default defineConfig(({_command, mode}) => {
  const config = {
    plugins: [react()],
    server: {
      port: 8083,
      hmr: {
        host: 'localhost',
        protocol: 'ws', 
      },
    },
    build: {
      target: 'es2015',       
      cssTarget: 'chrome79',   
      minify: 'terser',        
      terserOptions: {
        ecma: 2015,          
      },
      outDir: (mode == "production")  ? 'dist/PROD' : 'dist/UAT'
    }
  }

  return config;
})
