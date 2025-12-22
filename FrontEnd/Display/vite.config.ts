import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

export default defineConfig({
  plugins: [react()],
  build: {
    target: 'es2015',       
    cssTarget: 'chrome79',   
    minify: 'terser',        
    terserOptions: {
      ecma: 2015,          
    }
  }
})