// src/api/displayApi.ts
import { axiosInstanceDisplay } from './axiosInstance';
import { DisplayQueueItem } from '../types/Queue';
import { GenerateJwtTokenResponse } from '../types/Display';

    
// Fetch currently serving queue
export async function fetchServingQueueApi(jwtToken: string): Promise<DisplayQueueItem[]> {
  const response = await axiosInstanceDisplay.get<DisplayQueueItem[]>(`/GetQueues`, {
    headers: {
      'Display-Jwt': jwtToken,
    },
  }); 
  return response.data;
}

// Fetch missed queue
export async function fetchMissedQueueApi(jwtToken: string): Promise<DisplayQueueItem[]> {
  const response = await axiosInstanceDisplay.get<DisplayQueueItem[]>(`/GetMissedQueues`, {
    headers: {
      'Display-Jwt': jwtToken,
    },
  });
  return response.data;
}

export async function fetchMarqueeApi(jwtToken: string): Promise<string> {
  const response = await axiosInstanceDisplay.get<string>(`/GetMarquee`, {
    headers: {
      'Display-Jwt': jwtToken,
    },
  }); 
  return response.data;
}

export async function uploadVideoApi(file: File, title: string) {
  const formData = new FormData();
  formData.append("file", file);
  formData.append("title", title);
 
  const response = await axiosInstanceDisplay.post("Upload", formData, {
    headers: {
      "Content-Type": "multipart/form-data",
    },
  });

    return response.data;
  }

export async function generateJwtTokenApi(code: string): Promise<GenerateJwtTokenResponse> {
  const response = await axiosInstanceDisplay.post<GenerateJwtTokenResponse>('/GenerateJwtToken', {},{
      headers: {
        'Display-Code': code,
      },
    }
  );
  return response.data;
}