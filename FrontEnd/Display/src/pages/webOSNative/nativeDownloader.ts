declare global {
  interface Window {
    idcap?: any;
    PalmServiceBridge?: any;
  }
}

const INTERNAL_PATH = "file://internal/";
const LOCAL_HTTP_PATH = "http://127.0.0.1:9080/";

export interface DownloadOptions {
  url: string;
  filename: string;
  onSuccess?: () => void;
  onError?: (err: any) => void;
}

export function isIDCAPAvailable(): boolean {
  return typeof window.idcap !== 'undefined' && typeof window.idcap.request === 'function';
}

/**
 * Download video to internal storage using IDCAP
 */
export function downloadVideoToInternal(options: DownloadOptions) {
  const { url, filename, onSuccess, onError } = options;
  const destination = INTERNAL_PATH + filename;

  console.log(`[Download] Starting: ${url} → ${destination}`);

  if (!isIDCAPAvailable()) {
    console.error('[Download] IDCAP not available (idcap.js not loaded)');
    onError?.(new Error('IDCAP not available'));
    return;
  }

  // Start download
  window.idcap.request("idcap://storage/file/download", {
    parameters: {
      action: "start",
      source: url,
      destination: destination,
    },
    onSuccess: (result: any) => {
      const ticket = result.ticket;
      console.log(`[Download] Started with ticket: ${ticket}`);

      const pollInterval = setInterval(() => {
        window.idcap.request("idcap://storage/file/downloadstatus", {
          parameters: { ticket },
          onSuccess: (statusResult: any) => {
            console.log(`[Download] Status: ${statusResult.status}`);
            
            if (statusResult.status === "completed") {
              clearInterval(pollInterval);
              console.log(`[Download] COMPLETED!`);
              
              // Verify file
              window.idcap.request("idcap://storage/file/stat", {
                parameters: { path: destination },
                onSuccess: (statResult: any) => {
                  console.log(`[Download] FILE VERIFIED: ${statResult.size} bytes`);
                  
                  if (statResult.size < 1000) {
                    console.error(`[Download]  FILE TOO SMALL!`);
                    onError?.(new Error('Downloaded file is too small'));
                    return;
                  }
                  
                  onSuccess?.();
                },
                onFailure: (statErr: any) => {
                  console.error(`[Download]  FILE VERIFICATION FAILED:`, statErr);
                  onError?.(new Error('File not found after download'));
                }
              });
            } else if (statusResult.status === "failed" || statusResult.status === "cancelled") {
              clearInterval(pollInterval);
              console.error(`[Download]  Download ${statusResult.status}: ${statusResult.reason || 'unknown'}`);
              onError?.(new Error(`Download ${statusResult.status}`));
            }
            // Status is "downloading" or "paused" - keep polling
          },
          onFailure: (statusErr: any) => {
            clearInterval(pollInterval);
            console.error(`[Download]  Status check failed:`, statusErr);
            onError?.(statusErr);
          }
        });
      }, 500); // Poll every 500ms
    },
    onFailure: (err: any) => {
      console.error(`[Download] Failed to start:`, err);
      onError?.(err);
    },
  });
}

/**
 * Check if file exists using IDCAP
 */
export async function checkFileExists(filename: string): Promise<boolean> {
  const path = INTERNAL_PATH + filename;

  if (!isIDCAPAvailable()) {
    console.warn('[FileExists] IDCAP not available');
    return false;
  }

  try {
    await window.idcap.request("idcap://storage/file/stat", {
      parameters: { path },
    });
    return true;
  } catch {
    return false;
  }
}

/**
 * Delete video file using IDCAP
 */
export function deleteVideoFile(
  filename: string,
  onSuccess?: () => void,
  onError?: (err: any) => void
) {
  const path = INTERNAL_PATH + filename;

  if (!isIDCAPAvailable()) {
    console.error('[Delete] IDCAP not available');
    onError?.(new Error('IDCAP not available'));
    return;
  }

  window.idcap.request("idcap://storage/file/remove", {
    parameters: { path },
    onSuccess,
    onFailure: onError,
  });
}

/**
 * Get local file path
 */
export function getLocalVideoPath(filename: string): string {
  const httpPath = LOCAL_HTTP_PATH + filename;
  console.log(`[VideoPath] Converting to HTTP path: ${httpPath}`);
  return httpPath;
}