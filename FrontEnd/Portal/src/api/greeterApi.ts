import {  axiosInstanceGreeter } from './axiosInstance';
import { GreeterQueueResponse,Service, EditRemarksRequest, QueueStatuses} from '../types/greeter';
import { TypeofServices } from '../types/Queue';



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

export async function GetQueueStatusesApi(): Promise<QueueStatuses[]> {
    
    const response = await axiosInstanceGreeter.get<QueueStatuses[]>('/GetQueueStatuses', {});
    
    return response.data;
}     

export async function GetServiceListApi(): Promise<TypeofServices[]> {
    const response = await axiosInstanceGreeter.get<TypeofServices[]>('/GetServiceList');
    
    return response.data;
}     

export async function GreeterEditQueueRemarksApi(request: EditRemarksRequest ): Promise<GreeterQueueResponse> {
    const response = await axiosInstanceGreeter.post<GreeterQueueResponse>('/EditQueueRemarks', request);
    return response.data;
 
};

