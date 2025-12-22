import {  axiosInstanceGreeter } from './axiosInstance';
import { GreeterQueueResponse,Service} from '../types/greeter';


export async function GreeterCreateQueueApi(request: Service ): Promise<GreeterQueueResponse> {
    const response = await axiosInstanceGreeter.post<GreeterQueueResponse>('/CreateQueue', request);
    return response.data;
 
};

