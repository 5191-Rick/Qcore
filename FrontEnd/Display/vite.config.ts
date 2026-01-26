import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import zipPack, { Options } from "vite-plugin-zip-pack";

// eslint-disable-next-line @typescript-eslint/ban-ts-comment
// @ts-ignore
export default defineConfig(({_command, mode}) => {
  var outputDir = (mode == "production")  ? 'dist/PROD' : 'dist/UAT'; 
  var outputZip = (mode == "production")  ? 'Display.zip' : 'Display-UAT.zip'; 

  var zippackOptions: Options = { inDir: outputDir, outDir: outputDir, outFileName: outputZip };

  const config = {
    plugins: [react(),zipPack(zippackOptions)],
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
      outDir: outputDir
    }
  }

  return config;
})
