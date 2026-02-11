import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import 'vitest/config'
import zipPack, { Options } from "vite-plugin-zip-pack";

// eslint-disable-next-line @typescript-eslint/ban-ts-comment
// @ts-ignore
export default defineConfig(({_command, mode}) => {
  var outputDir = 'dist/UNKNOWN_MODE'; 
  var outputZip = 'Appointment.zip'; 
  
  switch (mode) {
    case "production":
	  outputDir = 'dist/PROD'; 
      outputZip = 'Appointment.zip'; 
	  break;
    case "uat":
	  outputDir = 'dist/UAT'; 
      outputZip = 'Appointment-UAT.zip'; 
	  break;
	case "sit":
	  outputDir = 'dist/SIT'; 
      outputZip = 'Appointment-SIT.zip'; 
	  break;

    default:
	  console.log("Mode has not been configured for " + mode);
  }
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
