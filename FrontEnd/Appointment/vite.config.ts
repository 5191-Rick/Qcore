import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import 'vitest/config'
import zipPack, { Options } from "vite-plugin-zip-pack";

// eslint-disable-next-line @typescript-eslint/ban-ts-comment
// @ts-ignore
export default defineConfig(({_command, mode}) => {
  var outputDir = (mode == "production")  ? 'dist/PROD' : 'dist/UAT'; 
  var outputZip = (mode == "production")  ? 'Appointment.zip' : 'Appointment-UAT.zip'; 

  var zippackOptions: Options = { inDir: outputDir, outDir: outputDir, outFileName: outputZip };

  const config = {
    plugins: [react(),zipPack(zippackOptions)],
    css: { 
      postcss: './postcss.config.js',
    },
    server: {
      port: 8084,
    
      hmr: {
        host: 'localhost',
        protocol: 'ws', 
      },
    },
    build: {
      outDir: outputDir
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
