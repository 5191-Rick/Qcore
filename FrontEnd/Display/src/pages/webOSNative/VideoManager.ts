import { axiosInstanceDisplay } from "../../api/axiosInstance";
import {
  downloadVideoToInternal,
  checkFileExists,
  deleteVideoFile,
  getLocalVideoPath,
} from "./nativeDownloader";
import {
  getStoredVideoMetadata,
  saveVideoMetadata,
  clearVideoMetadata,
} from "./videoCache";

interface CurrentVideoResponse {
  success: boolean;
  hasVideo: boolean;
  filename?: string;
  fullUrl?: string;
  uploadTime?: string;
  playlistUrls?: string[];
}


async function detectIDCAP(): Promise<boolean> {
  return new Promise((resolve) => {
    try {
      const ws = new WebSocket("ws://127.0.0.1:8153/idcap_command");
      const timeout = setTimeout(() => {
        ws.close();
        resolve(false);
      }, 1500);

      ws.onopen = () => {
        clearTimeout(timeout);
        ws.close();
        resolve(true);
      };

      ws.onerror = () => {
        clearTimeout(timeout);
        resolve(false);
      };
    } catch {
      resolve(false);
    }
  });
}

/**
 * Main video manager - works on both LG TV and web browser
 */
export class VideoManager {
  private onVideoReady?: (videoPath: string) => void;
  private onVideoCleared?: () => void;
  private onError?: (err: any) => void;
  private isLGTV: boolean = false;

  constructor(
    onVideoReady?: (videoPath: string) => void,
    onVideoCleared?: () => void,
    onError?: (err: any) => void
  ) {
    this.onVideoReady = onVideoReady;
    this.onVideoCleared = onVideoCleared;
    this.onError = onError;
  }

 
  async initialize(): Promise<void> {
    console.log("[VideoManager] Initializing...");

    this.isLGTV = await detectIDCAP();
    console.log("[VideoManager] Running on:", this.isLGTV ? "LG TV" : "Web Browser");

    try {
      const res = await axiosInstanceDisplay.get<CurrentVideoResponse>(
        "/GetCurrentVideo"
      );

      if (!res.data.success || !res.data.hasVideo) {
        console.log("[VideoManager] No video configured on backend");
        this.clearVideo();
        this.onVideoCleared?.();
        return;
      }

      if (res.data.fullUrl && res.data.filename) {
        await this.handleSingleVideo(
          res.data.fullUrl,
          res.data.filename,
          res.data.uploadTime
        );
        return;
      }

      console.warn("[VideoManager] Playlist not yet implemented");
      this.onVideoCleared?.();
    } catch (err) {
      console.error("[VideoManager] Initialization failed", err);
      this.onError?.(err);
      this.onVideoCleared?.();
    }
  }


  private async handleSingleVideo(
    fullUrl: string,
    filename: string,
    uploadTime?: string
  ): Promise<void> {
   
    if (!this.isLGTV) {
      console.log("[VideoManager] Browser mode - streaming from URL:", fullUrl);
      this.onVideoReady?.(fullUrl);
      return;
    }

    const cached = getStoredVideoMetadata();

    if (cached && cached.filename === filename && cached.fullUrl === fullUrl) {
      console.log("[VideoManager] Video unchanged, using cached version");

      const exists = await checkFileExists(filename);
      if (exists) {
        const localPath = getLocalVideoPath(filename);
        console.log("[VideoManager] Playing from local:", localPath);
        this.onVideoReady?.(localPath);
        return;
      } else {
        console.warn("[VideoManager] Cached metadata exists but file missing, re-downloading");
        clearVideoMetadata();
      }
    }

    console.log("[VideoManager] Downloading new video:", filename);
    this.downloadAndSave(fullUrl, filename, uploadTime);
  }

  private downloadAndSave(
    fullUrl: string,
    filename: string,
    uploadTime?: string
  ): void {
    const oldCached = getStoredVideoMetadata();
    if (oldCached && oldCached.filename !== filename) {
      console.log("[VideoManager] Deleting old video:", oldCached.filename);
      deleteVideoFile(oldCached.filename);
    }

    downloadVideoToInternal({
      url: fullUrl,
      filename: filename,
      onSuccess: () => {
        console.log("[VideoManager] Download complete, saving metadata");

        saveVideoMetadata({
          filename,
          fullUrl,
          uploadTime,
          downloadedAt: Date.now(),
        });

        const localPath = getLocalVideoPath(filename);
        this.onVideoReady?.(localPath);
      },
      onError: (err) => {
        console.error("[VideoManager] Download failed", err);
        this.onError?.(err);
        this.onVideoCleared?.();
      },
    });
  }

  /**
   * Handle video update from SignalR
   */
  async handleVideoUpdate(urls: string[]): Promise<void> {
    console.log("[VideoManager] SignalR update received:", urls);

    if (!urls || urls.length === 0) {
      console.log("[VideoManager] Video removed from backend");
      this.clearVideo();
      this.onVideoCleared?.();
      return;
    }

    await this.initialize();
  }

 
  private clearVideo(): void {
    if (this.isLGTV) {
      const cached = getStoredVideoMetadata();
      if (cached) {
        console.log("[VideoManager] Clearing local video:", cached.filename);
        deleteVideoFile(cached.filename);
        clearVideoMetadata();
      }
    }
  }
}