import { axiosInstanceTimeZone } from './axiosInstance';

export async function fetchCurrentTimeApi(): Promise<string> {
    const response = await axiosInstanceTimeZone.get<string>(
        '/Now'
    );

    return response.data;
}