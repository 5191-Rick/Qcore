import React, { useEffect, useRef, useState } from "react";
import { axiosInstanceDisplay } from "../../../api/axiosInstance";

interface UploadResponse {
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

interface VideoFile {
  filename: string;
  webPath: string;
  fullUrl: string;
  size: number;
  created: string;
  modified: string;
}

interface ListVideosResponse {
  success: boolean;
  files: VideoFile[];
  totalCount: number;
  maxVideosAllowed: number;
  isAtLimit: boolean;
  error?: string;
}

interface CurrentVideoResponse {
  success: boolean;
  hasVideo: boolean;
  filename?: string;
  fullUrl?: string;
  uploadTime?: string;
}

interface SelectedFile {
  file: File;
  previewUrl: string;
  id: string;
}

export default function VideoUploader() {
  const [selectedFiles, setSelectedFiles] = useState<SelectedFile[]>([]);
  const [isUploading, setIsUploading] = useState(false);
  const [uploadProgress, setUploadProgress] = useState(0);
  const [existingFiles, setExistingFiles] = useState<VideoFile[]>([]);
  const [currentVideos, setCurrentVideos] = useState<string[]>([]);
  const [maxVideos, setMaxVideos] = useState(10);

  const inputRef = useRef<HTMLInputElement | null>(null);

  useEffect(() => {
    fetchVideos();
    fetchCurrentVideo();
  }, []);

  const fetchCurrentVideo = async () => {
    try {
      const res = await axiosInstanceDisplay.get<CurrentVideoResponse>("/GetCurrentVideo");
      if (res.data.success && res.data.hasVideo && res.data.filename) {
        setCurrentVideos([res.data.filename]);
      }
    } catch (err) {
      console.error("Failed to fetch current video:", err);
    }
  };

  const fetchVideos = async () => {
    try {
      const res = await axiosInstanceDisplay.get<ListVideosResponse>("/ListVideos");
      if (res.data.success) {
        setExistingFiles(res.data.files);
        setMaxVideos(res.data.maxVideosAllowed);
      }
    } catch (err) {
      console.error("Failed to fetch videos:", err);
    }
  };

  const validateFile = (f: File): string | null => {
    if (!f.type.startsWith("video/")) return "Please select a valid video file.";
    if (f.size > 500 * 1024 * 1024) return "File too large (max 500MB).";
    return null;
  };

  const handleFileChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const files = Array.from(e.target.files || []);
    
    // Check if adding these files would exceed the limit
    const totalAfterUpload = existingFiles.length + files.length;
    if (totalAfterUpload > maxVideos) {
      alert(`Cannot upload ${files.length} file(s). Would exceed limit of ${maxVideos} videos.\nCurrent: ${existingFiles.length}, Attempting: ${files.length}`);
      return;
    }

    const newFiles: SelectedFile[] = [];
    const errors: string[] = [];

    files.forEach((file) => {
      const error = validateFile(file);
      if (error) {
        errors.push(`${file.name}: ${error}`);
        return;
      }

      // Check for duplicates
      const isDuplicate = selectedFiles.some(sf => 
        sf.file.name === file.name && sf.file.size === file.size
      );

      if (!isDuplicate) {
        newFiles.push({
          file,
          previewUrl: URL.createObjectURL(file),
          id: `${file.name}-${Date.now()}-${Math.random()}`
        });
      }
    });

    if (errors.length > 0) {
      alert("Some files were skipped:\n" + errors.join("\n"));
    }

    setSelectedFiles(prev => [...prev, ...newFiles]);
    
    // Reset input
    if (inputRef.current) inputRef.current.value = "";
  };

  const handleRemoveFile = (id: string) => {
    setSelectedFiles(prev => {
      const fileToRemove = prev.find(f => f.id === id);
      if (fileToRemove) {
        URL.revokeObjectURL(fileToRemove.previewUrl);
      }
      return prev.filter(f => f.id !== id);
    });
  };

  const handleClearAll = () => {
    selectedFiles.forEach(f => URL.revokeObjectURL(f.previewUrl));
    setSelectedFiles([]);
    setUploadProgress(0);
    if (inputRef.current) inputRef.current.value = "";
  };

  const uploadVideos = async () => {
    if (selectedFiles.length === 0) return alert("No files selected");

    const formData = new FormData();
    selectedFiles.forEach(sf => {
      formData.append("files", sf.file);
    });

    try {
      setIsUploading(true);
      setUploadProgress(0);

      const res = await axiosInstanceDisplay.post<UploadResponse>(
        "/UploadVideo",
        formData,
        {
          headers: { "Content-Type": "multipart/form-data" },
          onUploadProgress: (progressEvent: any) => {
            if (progressEvent.total) {
              const percent = Math.round((progressEvent.loaded / progressEvent.total) * 100);
              setUploadProgress(percent);
            }
          },
        } as any
      );

      if (res.data.success && res.data.uploadedVideos) {
        const uploadedNames = res.data.uploadedVideos.map(v => v.filename);
        alert(` ${res.data.message}\n\nUploaded:\n${uploadedNames.join('\n')}\n\nAll displays will update automatically via SignalR.`);
        
        setCurrentVideos(uploadedNames);
        fetchVideos();
        handleClearAll();
      } else {
        alert(`Upload failed: ${res.data.error}`);
      }
    } catch (err: any) {
      console.error("Upload error:", err);
      alert("Upload failed. Check console for details.");
    } finally {
      setIsUploading(false);
      setUploadProgress(0);
    }
  };

  const deleteVideo = async (filename: string) => {
    if (!confirm(`Delete "${filename}"?`)) return;

    try {
      const res = await axiosInstanceDisplay.delete<{ success: boolean; error?: string }>(
        `/DeleteVideo`,
        { params: { filename } }
      );
      if (res.data.success) {
        alert(" Video deleted");
        setCurrentVideos(prev => prev.filter(v => v !== filename));
        fetchVideos();
        fetchCurrentVideo();
      } else {
        alert(`❌ Delete failed: ${res.data.error}`);
      }
    } catch (err) {
      console.error("Delete error:", err);
      alert("Delete failed. Check console for details.");
    }
  };

  return (
    <div className="p-6 max-w-4xl mx-auto bg-white shadow rounded">
      <h2 className="text-2xl font-bold mb-4">📺 Upload Display Videos</h2>

      <div className="mb-4 p-4 bg-blue-50 border border-blue-200 rounded">
        <p className="text-sm text-blue-800">
          📹 Select one or multiple videos to upload. Videos will play in sequence on all displays.
        </p>
        <p className="text-xs text-blue-600 mt-1">
          Storage: {existingFiles.length} / {maxVideos} videos
        </p>
      </div>

      <input
        ref={inputRef}
        type="file"
        accept="video/*"
        multiple
        onChange={handleFileChange}
        className="mb-4 block w-full text-sm text-gray-700 file:mr-4 file:py-2 file:px-4 file:rounded file:border-0 file:text-sm file:font-semibold file:bg-blue-50 file:text-blue-700 hover:file:bg-blue-100"
      />

      {selectedFiles.length > 0 && (
        <div className="mb-4">
          <div className="flex justify-between items-center mb-2">
            <h3 className="font-semibold">Selected Videos ({selectedFiles.length})</h3>
            <button
              onClick={handleClearAll}
              disabled={isUploading}
              className="text-sm px-3 py-1 bg-gray-400 text-white rounded hover:bg-gray-500 disabled:opacity-50"
            >
              Clear All
            </button>
          </div>
          
          <div className="grid grid-cols-2 gap-3">
            {selectedFiles.map((sf) => (
              <div
                key={sf.id}
                className="relative border-2 border-gray-300 rounded overflow-hidden cursor-pointer hover:border-red-500 transition-colors"
                onClick={() => handleRemoveFile(sf.id)}
                title="Click to remove"
              >
                <video src={sf.previewUrl} className="w-full h-32 object-cover" />
                <div className="absolute inset-0 bg-black bg-opacity-0 hover:bg-opacity-30 transition-opacity flex items-center justify-center">
                  <span className="text-white opacity-0 hover:opacity-100 text-2xl font-bold">✕</span>
                </div>
                <div className="p-2 bg-gray-50">
                  <p className="text-xs font-medium truncate">{sf.file.name}</p>
                  <p className="text-xs text-gray-500">{(sf.file.size / 1024 / 1024).toFixed(2)} MB</p>
                </div>
              </div>
            ))}
          </div>
        </div>
      )}

      <div className="flex gap-3 mb-6">
        <button
          onClick={uploadVideos}
          disabled={selectedFiles.length === 0 || isUploading}
          className="px-6 py-3 bg-green-600 text-white rounded font-semibold disabled:opacity-50 hover:bg-green-700 transition-colors"
        >
          {isUploading 
            ? `Uploading... ${uploadProgress}%` 
            : `Upload ${selectedFiles.length} Video${selectedFiles.length !== 1 ? 's' : ''} & Broadcast`}
        </button>
      </div>

      {currentVideos.length > 0 && (
        <div className="mb-6 p-4 bg-green-50 border border-green-200 rounded">
          <p className="text-sm text-green-800 mb-2">🔴 Currently Broadcasting Playlist:</p>
          <ul className="space-y-2">
            {currentVideos.map((filename, index) => (
              <li key={filename} className="flex justify-between items-center">
                <div className="flex items-center gap-2">
                  <span className="text-xs bg-green-600 text-white px-2 py-1 rounded font-bold">
                    {index + 1}
                  </span>
                  <strong className="text-green-900 text-sm">{filename}</strong>
                </div>
                <button
                  onClick={() => deleteVideo(filename)}
                  className="px-3 py-1 bg-red-600 text-white rounded text-xs hover:bg-red-700"
                >
                  Delete
                </button>
              </li>
            ))}
          </ul>
        </div>
      )}

      {existingFiles.length > 0 && (
        <div>
          <h3 className="font-semibold mb-2">Video Library ({existingFiles.length})</h3>
          <ul className="space-y-2">
            {existingFiles.map((v) => {
              const isLive = currentVideos.includes(v.filename);
              return (
                <li
                  key={v.filename}
                  className={`flex justify-between items-center bg-gray-100 p-3 rounded ${
                    isLive ? 'border-2 border-green-500' : ''
                  }`}
                >
                  <div>
                    <span className="font-medium">{v.filename}</span>
                    {isLive && (
                      <span className="ml-2 text-xs bg-green-500 text-white px-2 py-1 rounded font-bold">
                        LIVE
                      </span>
                    )}
                    <div className="text-xs text-gray-500 mt-1">
                      {(v.size / 1024 / 1024).toFixed(2)} MB • {v.created}
                    </div>
                  </div>
                  <button
                    onClick={() => deleteVideo(v.filename)}
                    className="px-3 py-1 bg-red-500 text-white rounded text-sm hover:bg-red-600"
                  >
                    Delete
                  </button>
                </li>
              );
            })}
          </ul>
        </div>
      )}
    </div>
  );
}