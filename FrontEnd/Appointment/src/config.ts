export const config = {
  apiUrl: import.meta.env.VITE_API_BASE_URL || "MissingApiUrlInConfig.ts",
  signalRUrl: import.meta.env.VITE_SIGNALR_URL || "MissingSignalRUrlInConfig.ts",
  eKioskUrl: import.meta.env.VITE_EKIOSK_URL || "MissingEkioskUrlInConfig.ts",
};