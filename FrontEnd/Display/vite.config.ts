import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import zipPack, { Options } from "vite-plugin-zip-pack";

// eslint-disable-next-line @typescript-eslint/ban-ts-comment
// @ts-ignore
export default defineConfig(({_command, mode}) => {
  var outputDir = 'dist/UNKNOWN_MODE'; 
  var outputZip = 'Display.zip'; 
  
  switch (mode) {
    case "production":
	  outputDir = 'dist/PROD'; 
      outputZip = 'Display.zip'; 
	  break;
    case "uat":
	  outputDir = 'dist/UAT'; 
      outputZip = 'Display-UAT.zip'; 
	  break;
	case "sit":
	  outputDir = 'dist/SIT'; 
      outputZip = 'Display-SIT.zip'; 
	  break;

    default:
	  console.log("Mode has not been configured for " + mode);
  }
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
