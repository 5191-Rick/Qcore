import { UserContextType } from '../types/UserContext';
import {axiosInstanceQcore} from './axiosInstance';

  export async function fetchUserContextApi(): Promise<UserContextType> {
    const response = await axiosInstanceQcore.get<UserContextType>('/UserContext');
    return response.data;
  }
