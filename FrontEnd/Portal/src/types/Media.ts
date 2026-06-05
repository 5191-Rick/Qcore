
export interface UploadResponse {
  success: boolean;
  uploadedVideos?: Array<{
    filename: string;
    webPath: string;
    fullUrl: string;
    size: number;
    uploadTime: string;
  }>;
  videoCount?: number;
  message?: string;
  error?: string;
}

export interface MediaFile {
  guid: string;
  length: number;
  filename: string;
  webPath: string;
  fullUrl: string;
  size: number;
  uploadTime: string;
  modified: string;
  mediaTypeId: number;
}

export interface ListMediaResponse {
  success: boolean;
  files: MediaFile[];
  maxMediaAllowed: number;
  isAtLimit: boolean;
  error?: string;
}

export interface CurrentVideoResponse {
  success: boolean;
  hasVideo: boolean;
  filename?: string;
  fullUrl?: string;
  uploadTime?: string;
}

export interface SelectedFile {
  file: File;
  previewUrl: string;
}