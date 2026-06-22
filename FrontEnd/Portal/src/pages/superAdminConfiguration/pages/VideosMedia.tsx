import { useState } from "react";
import { useQuery, useQueryClient } from "@tanstack/react-query";
import {
  getVideoList,
  deleteMediaByGuid,
  uploadMediaFile,
} from "../../../api/mediaApi";
import { useOutletContext } from "react-router-dom";
import {Trash2, Video} from "lucide-react";
import DeleteModal from "../components/DeleteModal";
import AddModal, { FormField as AddFormField } from "../components/AddModal";
import Pagination from "../components/pagination";
import { usePagination } from "../hooks/usePagination";
import {
  MediaFile,
  ListMediaResponse,
  SelectedFile,
} from "../../../types/Media";
import { config } from "../../../config";
import { IoMdAttach } from "react-icons/io";

interface OutletContext {
  isAddModalOpen: boolean;
  setIsAddModalOpen: (open: boolean) => void;
}

const VideosMedia = () => {
  const queryClient = useQueryClient();
  const { isAddModalOpen, setIsAddModalOpen } =
    useOutletContext<OutletContext>();

  const [isDeleteOpen, setIsDeleteOpen] = useState(false);
  const [selectedVideo, setSelectedVideo] =
    useState<MediaFile | null>(null);

  const [selectedFile, setSelectedFile] = useState<SelectedFile | null>(null);
  const [isUploading, setIsUploading] = useState(false);

  const mediaApiUrl = `${config.apiUrl}/api/Media/Media/`;

  const {
    data: videosResponse,
    isLoading,
    error,
  } = useQuery<ListMediaResponse>({
    queryKey: ["videos"],
    queryFn: getVideoList,
  });

  const videos = videosResponse?.files || [];

  const {
    currentPage,
    totalPages,
    paginatedData: paginatedVideos,
    handlePageChange,
  } = usePagination({ data: videos });

  const handleDeleteClick = (video: MediaFile) => {
    setSelectedVideo(video);
    setIsDeleteOpen(true);
  };

  const handleDeleteConfirm = async () => {
    if (!selectedVideo) return;
    await deleteMediaByGuid(selectedVideo.guid);
    queryClient.invalidateQueries({ queryKey: ["videos"] });
    setIsDeleteOpen(false);
  };

  const handleAddConfirm = async () => {
  if (!selectedFile?.file) return;

  setIsUploading(true);

  try {
    const res = await uploadMediaFile(
      selectedFile.file,
    );

    if (res.success) {
      queryClient.invalidateQueries({ queryKey: ["videos"] });
      setIsAddModalOpen(false);
      setSelectedFile(null);
    }
  } finally {
    setIsUploading(false);
  }
};

  const getAddFields = (): AddFormField[] => {
  return [
    {
      name: "file",
      label: "Upload Video",
      type: "text",
      required: true,
      defaultValue: null,
      renderCustom: () => {
        return (
          <div className="space-y-3">
            <div className="file-selector">
              <IoMdAttach />
              <input
                type="file"
                accept="video/*"
                onChange={(e) => {
                  const file = e.target.files?.[0];

                  if (file) {
                    setSelectedFile({
                      file,
                      previewUrl: URL.createObjectURL(file),
                    });
                  }
                }}
                className="block w-full text-sm "
              />
            </div>

            {selectedFile?.previewUrl && (
              <video
                src={selectedFile.previewUrl}
                className="w-full h-64 object-cover"
                controls
              />
            )}

            {selectedFile && (
              <div className="text-sm text-gray-600">
                {selectedFile.file.name} (
                {(selectedFile.file.size / 1024 / 1024).toFixed(2)} MB)
              </div>
            )}

            {isUploading && (
              <div className="text-sm text-blue-600">
                Uploading... 
              </div>
            )}
          </div>
        );
      },
    },
  ];
};

  return (
    <>
      {isLoading && (
        <div className="flex items-center justify-center p-12">
          <div className="text-gray-500">Loading...</div>
        </div>
      )}

      {error && (
        <div className="flex items-center justify-center p-12">
          <div className="text-red-500">
            Error: {(error as Error).message}
          </div>
        </div>
      )}

      {!isLoading && !error && videos.length === 0 && (
        <div className="flex items-center justify-center p-12">
          <div className="text-gray-500">No videos found</div>
        </div>
      )}

      {!isLoading && !error && videos.length > 0 && (
        <>
          <div className="overflow-x-auto">
            <table className="w-full">
              <thead>
                <tr className="bg-primary border-b border-gray-200">
                  <th className="table-header-cell px-6 py-3 text-middle text-sm border-r border-gray-200">
                  File Name
                  </th>
                  <th className="table-header-cell px-6 py-3 text-middle text-sm border-r border-gray-200">
                  Size
                  </th>
                  <th className="table-header-cell px-6 py-3 text-middle text-sm border-r border-gray-200">
                  File Type
                  </th>
                  <th className="table-header-cell px-6 py-3 text-middle text-sm border-r border-gray-200">
                  Upload Time
                  </th>
                  {/* <th className="table-header-cell px-6 py-3 text-middle text-sm border-r border-gray-200">
                  Preview
                  </th> */}
                  <th className="table-header-cell px-2 py-3 text-middle text-sm border-r border-gray-200 w-20">
                  Actions</th>
                </tr>
              </thead>

              <tbody>
                {paginatedVideos.map((video, index) => (
                  <tr
                    key={video.filename}
                    className={`border-b border-gray-200 ${
                      index % 2 === 0 ? "bg-white" : "bg-gray-100"
                    } hover:bg-gray-100`}
                  >
                    <td className="px-6 py-4 text-sm text-gray-800 border-r border-gray-200">
                      {video.filename}
                    </td>

                    <td className="px-6 py-4 text-sm border-r border-gray-200">
                      {(video.size / 1024 / 1024).toFixed(2)} MB
                    </td>

                    <td className="px-6 py-4 text-sm border-r border-gray-200">
                      {video.filename.split(".").pop()?.toUpperCase()}
                    </td>

                    <td className="px-6 py-4 text-sm border-r border-gray-200">
                      {video.uploadTime}
                    </td>
                    
                    {/* <td className="px-6 py-4 text-sm border-r border-gray-200 flex justify-center">
                      <video src={`${mediaApiUrl}${video.guid}`} className="w-64 h-32 object-cover" controls />
                    </td> */}

                    <td className="px-6 py-4">
                      <div className="p-0.5 flex items-center justify-center gap-x-0.5">
                        <button
                          onClick={() => {
                            window.open(`${mediaApiUrl}${video.guid}`)
                          }}
                          className="btn-icon btn-icon-edit cursor-pointer"
                          title="Preview"
                        >
                          <Video size={18} />
                        </button>
                        <button
                          onClick={() => handleDeleteClick(video)}
                          className="btn-icon btn-icon-edit cursor-pointer"
                          title="Delete"
                        >
                          <Trash2 size={18} />
                        </button>
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>

          <Pagination
            currentPage={currentPage}
            totalPages={totalPages}
            totalItems={videos.length}
            itemLabel="videos"
            onPageChange={handlePageChange}
          />
        </>
      )}

      <DeleteModal
        isOpen={isDeleteOpen}
        onClose={() => setIsDeleteOpen(false)}
        itemName={selectedVideo?.filename || ""}
        onConfirm={handleDeleteConfirm}
      />

      <AddModal
        isOpen={isAddModalOpen}
        onClose={() => {
          setIsAddModalOpen(false)
          setSelectedFile(null)
        }}        
        title="Upload Video"
        fields={getAddFields()}
        onConfirm={handleAddConfirm}
      />
    </>
  );
};

export default VideosMedia;