import { axiosInstanceModuleSelect } from './axiosInstance'; 
import { UserModule } from '../types/Module';

export const fetchUserModuleListApi = async (): Promise<UserModule[]> => {
    const response = await axiosInstanceModuleSelect.get<UserModule[]>('/GetUserModuleList');
    return response.data;
  }
