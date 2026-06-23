import { axiosInstanceDisplay } from "../../api/axiosInstance";
import { config } from "../../config";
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

export interface Media {
  guid: string;
  filename: string;
  size: number;
  priority: number;
  uploadTime: string;
  fullUrl: string;
  webPath: string;
}

export interface CurrentMediaResponse {
  success: boolean;
  isImages: boolean;
  isVideo: boolean;
  mediaList: Media[];
}

/**
 * Main video manager for LG TV - handles download, caching, and playback
 */
export class VideoManager {
  // private guid: string;
  private onVideoReady?: (localPath: string) => void;
  private onVideoCleared?: () => void;
  private onError?: (err: any) => void;
  guid: string | null;

  constructor(
    guid: string | null,
    onVideoReady?: (localPath: string) => void,
    onVideoCleared?: () => void,
    onError?: (err: any) => void,
  ) {
    this.guid = guid;
    this.onVideoReady = onVideoReady;
    this.onVideoCleared = onVideoCleared;
    this.onError = onError;
  }

  /**
   * Initialize video on TV boot
   */
  async initialize(): Promise<void> {
    console.log("[VideoManager] Initializing...");

    try {
      // Fetch current video from backend
      const res =
        await axiosInstanceDisplay.get<CurrentMediaResponse>(
          `/GetCurrentDisplayMedia/${this.guid}`,
        );
        
      if (!res.data.success || !res.data.isVideo) {
        console.log("[VideoManager] No video configured on backend");
        this.clearLocalVideo();
        this.onVideoCleared?.();
        return;
      }

      console.log(`[VideoManager] Video URL: ${config.apiUrl}/api/Media/Media/${res.data.mediaList[0].guid}`)
      // Handle single video (backwards compatibility)
      if (res.data.mediaList[0].fullUrl && res.data.mediaList[0].filename && res.data.isVideo) {
        await this.handleSingleVideo(
          `${config.apiUrl}/api/Media/Media/${res.data.mediaList[0].guid}`,
          res.data.mediaList[0].filename,
          res.data.mediaList[0].uploadTime,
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

  /**
   * Handle single video download and playback
   */
  private async handleSingleVideo(
    fullUrl: string,
    filename: string,
    uploadTime?: string,
  ): Promise<void> {
    const cached = getStoredVideoMetadata();

    // Check if video is already downloaded and unchanged
    if (cached && cached.filename === filename && cached.fullUrl === fullUrl) {
      console.log("[VideoManager] Video unchanged, using cached version");

      const exists = await checkFileExists(filename);
      if (exists) {
        const localPath = getLocalVideoPath(filename);
        console.log("[VideoManager] Playing from local:", localPath);
        this.onVideoReady?.(localPath);
        return;
      } else {
        console.warn(
          "[VideoManager] Cached metadata exists but file missing, re-downloading",
        );
        clearVideoMetadata();
      }
    }

    // Video changed or not cached - download new video
    console.log("[VideoManager] Downloading new video:", filename);
    this.downloadAndSave(fullUrl, filename, uploadTime);
  }

  /**
   * Download video and save to internal storage
   */
  private downloadAndSave(
    fullUrl: string,
    filename: string,
    uploadTime?: string,
  ): void {
    // If there's an old cached video, delete it first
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
  async handleVideoUpdate(): Promise<void> {
    console.log("[VideoManager] SignalR media updated");
    this.clearLocalVideo();
    this.onVideoCleared?.();
    // Re-initialize to check and download if needed
    await this.initialize();
  }

  /**
   * Clear local video and metadata
   */
  private clearLocalVideo(): void {
    const cached = getStoredVideoMetadata();
    if (cached) {
      console.log("[VideoManager] Clearing local video:", cached.filename);
      deleteVideoFile(cached.filename);
      clearVideoMetadata();
    }
  }
}

// import {
//   downloadVideoToInternal,
//   checkFileExists,
//   deleteVideoFile,
//   getLocalVideoPath,
// } from "./nativeDownloader";
// import {
//   getStoredVideoMetadata,
//   saveVideoMetadata,
//   clearVideoMetadata,
// } from "./videoCache";

// /**
//  * Main video manager for LG TV - handles download, caching, and playback
//  */
// export class VideoManager {
//   private onVideoReady?: (localPath: string) => void;
//   private onVideoCleared?: () => void;
//   private onError?: (err: any) => void;

//   constructor(
//     onVideoReady?: (localPath: string) => void,
//     onVideoCleared?: () => void,
//     onError?: (err: any) => void
//   ) {
//     this.onVideoReady = onVideoReady;
//     this.onVideoCleared = onVideoCleared;
//     this.onError = onError;
//   }

//   /**
//    * Initialize video on TV boot
//    */
//   async initialize(): Promise<void> {
//     console.log("[VideoManager] Initializing...");

//     try {
//       //const testUrl = "https://slapi.takeq.online/Media/Big_Buck_Bunny_360_10s_1MB_20251225124616931.mp4";
//       const testUrl = "https://test-videos.co.uk/vids/bigbuckbunny/mp4/h264/360/Big_Buck_Bunny_360_10s_1MB.mp4";
//      // const testUrl = "https://13.212.213.80:8080/Media/Big_Buck_Bunny_360_10s_1MB_20251225124616931.mp4";
//       const testFilename = "Big_Buck_Bunny_360_10s_1MB_20251225124616931.mp4";

//       console.log("[VideoManager] test- Downloading from alternative URL:", testUrl);

//       await this.handleSingleVideo(testUrl, testFilename);
//       return;

//     } catch (err) {
//       console.error("[VideoManager] Initialization failed", err);
//       this.onError?.(err);
//       this.onVideoCleared?.();
//     }
//   }

//   /**
//    * Handle single video download and playback
//    */
//   private async handleSingleVideo(
//     fullUrl: string,
//     filename: string,
//     uploadTime?: string
//   ): Promise<void> {
//     const cached = getStoredVideoMetadata();

//     // Check if video is already downloaded and unchanged
//     if (cached && cached.filename === filename && cached.fullUrl === fullUrl) {
//       console.log("[VideoManager] Video unchanged, using cached version");

//       const exists = await checkFileExists(filename);
//       if (exists) {
//         const localPath = getLocalVideoPath(filename);
//         console.log("[VideoManager] Playing from local:", localPath);
//         this.onVideoReady?.(localPath);
//         return;
//       } else {
//         console.warn("[VideoManager] Cached metadata exists but file missing, re-downloading");
//         clearVideoMetadata();
//       }
//     }

//     // Video changed or not cached - download new video
//     console.log("[VideoManager] Downloading new video:", filename);
//     this.downloadAndSave(fullUrl, filename, uploadTime);
//   }

//   /**
//    * Download video and save to internal storage
//    */
//   private downloadAndSave(
//     fullUrl: string,
//     filename: string,
//     uploadTime?: string
//   ): void {
//     // If there's an old cached video, delete it first
//     const oldCached = getStoredVideoMetadata();
//     if (oldCached && oldCached.filename !== filename) {
//       console.log("[VideoManager] Deleting old video:", oldCached.filename);
//       deleteVideoFile(oldCached.filename);
//     }

//     downloadVideoToInternal({
//       url: fullUrl,
//       filename: filename,
//       onSuccess: () => {
//         console.log("[VideoManager] Download complete, saving metadata");

//         saveVideoMetadata({
//           filename,
//           fullUrl,
//           uploadTime,
//           downloadedAt: Date.now(),
//         });

//         const localPath = getLocalVideoPath(filename);
//         this.onVideoReady?.(localPath);
//       },
//       onError: (err) => {
//         console.error("[VideoManager] Download failed", err);
//         this.onError?.(err);
//         this.onVideoCleared?.();
//       },
//     });
//   }

//   /**
//    * Handle video update from SignalR
//    */
//   async handleVideoUpdate(urls: string[]): Promise<void> {
//     console.log("[VideoManager] SignalR update received:", urls);

//     if (!urls || urls.length === 0) {
//       console.log("[VideoManager] Video removed from backend");
//       this.clearLocalVideo();
//       this.onVideoCleared?.();
//       return;
//     }

//     // Re-initialize to check and download if needed
//     await this.initialize();
//   }

//   /**
//    * Clear local video and metadata
//    */
//   private clearLocalVideo(): void {
//     const cached = getStoredVideoMetadata();
//     if (cached) {
//       console.log("[VideoManager] Clearing local video:", cached.filename);
//       deleteVideoFile(cached.filename);
//       clearVideoMetadata();
//     }
//   }
// }
