import { axiosInstanceDisplay, axiosInstanceMedia } from "./axiosInstance";
import {
  UploadResponse,
  ListMediaResponse as ListMediaResponse,
  CurrentVideoResponse,
} from "../types/Media";

export const getCurrentVideo = async () => {
  const res = await axiosInstanceDisplay.get<CurrentVideoResponse>(
    "/GetCurrentVideo"
  );
  return res.data;
};

export const getVideoList = async () => {
  const res = await axiosInstanceMedia.get<ListMediaResponse>(
    "/ListVideos"
  );
  return res.data;
};

export const getImagesList = async () => {
  const res = await axiosInstanceMedia.get<ListMediaResponse>(
    "/ListImages"
  );
  return res.data;
};

export const uploadMediaFile = async (
  file: File,
) => {
  const formData = new FormData();
  formData.append("files", file);

  const res = await axiosInstanceMedia.post<UploadResponse>(
    "/UploadMedia",
    formData,
    {
      headers: { "Content-Type": "multipart/form-data" },
    }
  );

  return res.data;
};

export const deleteMediaByGuid = async (mediaGuid : string) => {
  const res = await axiosInstanceMedia.delete<{
    success: boolean;
    error?: string;
  }>(`/DeleteMedia/${mediaGuid}`);

  return res.data;
};