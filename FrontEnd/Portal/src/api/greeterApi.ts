import {  axiosInstanceGreeter } from './axiosInstance';
import { GreeterQueueResponse,Service, EditRemarksRequest} from '../types/greeter';



export async function GreeterCreateQueueApi(request: Service ): Promise<GreeterQueueResponse> {
    const response = await axiosInstanceGreeter.post<GreeterQueueResponse>('/CreateQueue', request);
    return response.data;
 
};

// In greeterApi.ts

export async function GetQueueListApi(queueNumberFilter?: string): Promise<GreeterQueueResponse[]> {
    const params = queueNumberFilter ? { queueNumberFilter } : {};
    
    const response = await axiosInstanceGreeter.get<GreeterQueueResponse[]>('/GetQueueList', {
        params
    });
    
    return response.data;
}     

export async function GreeterEditQueueRemarksApi(request: EditRemarksRequest ): Promise<GreeterQueueResponse> {
    const response = await axiosInstanceGreeter.post<GreeterQueueResponse>('/EditQueueRemarks', request);
    return response.data;
 
};

