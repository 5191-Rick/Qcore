/* export const config = {
  apiUrl: import.meta.env.VITE_API_BASE_URL || "MissingApiUrlInConfig.ts",
  signalRUrl: import.meta.env.VITE_SIGNALR_URL || "MissingSignalRUrlInConfig.ts",
}; */

export const config = {
  apiUrl:
    (window as any).__CONFIG__?.apiUrl ||
    import.meta.env.VITE_API_BASE_URL ||
    "MissingApiUrl",

  signalRUrl:
    (window as any).__CONFIG__?.signalRUrl ||
    import.meta.env.VITE_SIGNALR_URL ||
    "MissingSignalRUrl",
};