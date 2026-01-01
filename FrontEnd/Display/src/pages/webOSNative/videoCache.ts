const VIDEO_METADATA_KEY = "currentVideoMetadata";

export interface VideoMetadata {
  filename: string;
  fullUrl: string;
  uploadTime?: string;
  downloadedAt: number;
}

export function getStoredVideoMetadata(): VideoMetadata | null {
  try {
    const raw = localStorage.getItem(VIDEO_METADATA_KEY);
    if (!raw) return null;
    return JSON.parse(raw);
  } catch (err) {
    console.error("[Cache] Failed to read data", err);
    return null;
  }
}

export function saveVideoMetadata(metadata: VideoMetadata): void {
  try {
    localStorage.setItem(VIDEO_METADATA_KEY, JSON.stringify(metadata));
    console.log("[Cache] Metadata saved:", metadata.filename);
  } catch (err) {
    console.error("[Cache] Failed to save data", err);
  }
}

export function clearVideoMetadata(): void {
  localStorage.removeItem(VIDEO_METADATA_KEY);
  console.log("[Cache] Metadata cleared");
}