import { UserContextType } from '../types/UserContext';
import {axiosInstanceQcore, axiosInstanceAccount} from './axiosInstance';

  export async function fetchUserContextApi(): Promise<UserContextType> {
    const response = await axiosInstanceQcore.get<UserContextType>('/UserContext');
    return response.data;
  }

  export async function fetchIsSuperAdminApi(): Promise<boolean> {
    const response = await axiosInstanceAccount.get<boolean>('/IsSuperAdmin');
    return response.data;
  }
