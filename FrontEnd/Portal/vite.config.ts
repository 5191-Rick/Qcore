import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import zipPack, { Options } from "vite-plugin-zip-pack";
import 'vitest/config'

// eslint-disable-next-line @typescript-eslint/ban-ts-comment
// @ts-ignore

export default defineConfig(({_command, mode}) => {  var outputDir = 'dist/UNKNOWN_MODE'; 
  var outputZip = 'Portal.zip'; 
  
  switch (mode) {
    case "production":
	  outputDir = 'dist/PROD'; 
      outputZip = 'Portal.zip'; 
	  break;
    case "uat":
	  outputDir = 'dist/UAT'; 
      outputZip = 'Portal-UAT.zip'; 
	  break;
	case "sit":
	  outputDir = 'dist/SIT'; 
      outputZip = 'Portal-SIT.zip'; 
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
      port: 8081,
    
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
