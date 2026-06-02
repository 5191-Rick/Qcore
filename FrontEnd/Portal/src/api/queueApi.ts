// src/api/queueApi.ts
import {axiosInstanceModuleSelect, axiosInstanceServicePoint} from './axiosInstance';
import { QueueItem,QueueRegistrationResponse,ServicePoint,CreateQueueD,TypeofServices,SearchQueueRespond} from '../types/Queue';
import axiosInstance from './axiosInstance';

export async function registerQueueApi(): Promise<QueueRegistrationResponse> {
    const response = await axiosInstance.post<QueueRegistrationResponse>('/CreateQueue');
    return response.data;

}

export async function fetchQueuesApi(guid: string): Promise<QueueItem[]> {
  const response = await axiosInstanceServicePoint.get<QueueItem[]>(`/GetQueueList/${guid}`);
  return response.data;
}

export async function fetchStoredQueueListApi(guid: string): Promise<QueueItem[]> {
  const response = await axiosInstanceServicePoint.get<QueueItem[]>(`/GetStoredQueueList/${guid}`);
  return response.data;
}


//teller or superadmin 
export async function fetchServicePointModulesApi(): Promise<ServicePoint[]> {
  const response = await axiosInstanceModuleSelect.get<ServicePoint[]>('/GetServicePointList');
  return response.data;
}

//Deposit or Insurance    
export async function fetchServicesTypeApi(): Promise<TypeofServices[]>{
  const response= await axiosInstanceServicePoint.get<TypeofServices[]>('/GetServiceList');
  return response.data;
}

export async function callNextQueueApi(servicePointGuid: string): Promise<QueueItem> {
  const response = await axiosInstanceServicePoint.post<QueueItem>('/CallNextQueue', servicePointGuid);
  return response.data;
}

export async function endQueueApi(servicePointGuid: string): Promise<QueueItem> {
  const response = await axiosInstanceServicePoint.post<QueueItem>('/EndQueue', servicePointGuid);
  return response.data;
}

export async function missQueueApi(servicePointGuid: string): Promise<QueueItem> {
  const response = await axiosInstanceServicePoint.post<QueueItem>('/MissQueue', servicePointGuid);
  return response.data;
}

export async function storeQueueApi(servicePointGuid: string): Promise<QueueItem> {
  const response = await axiosInstanceServicePoint.post<QueueItem>('/StoreQueue', servicePointGuid);
  return response.data;
}

export async function selectCallQueueApi(servicePointGuid: string, queueGuid: string): Promise<QueueItem> {
   const body = {
    servicePointGuid,   
    queueGuid,
  };
  const response = await axiosInstanceServicePoint.post<QueueItem>('/CallQueue',body)
  return response.data 
}

export async function transferQueueApi(servicePointGuid: string, serviceGuid: string): Promise<QueueItem> {
  const body = {
    servicePointGuid,
    serviceGuid,
  };
  const response = await axiosInstanceServicePoint.post<QueueItem>('/TransferQueue', body);
  return response.data;
}

export async function createQueueApi(servicePointGuid: string, serviceGuid: string, remarked? : string): Promise<CreateQueueD> {
  const body = {
    servicePointGuid,
    serviceGuid,
    remarks:remarked || '',
  };
  const response = await axiosInstanceServicePoint.post<CreateQueueD>('/CreateQueue', body);
  return response.data;
}

export async function ReactivateQueueApi(servicePointGuid: string, queueGuid: string): Promise<QueueItem> {
   const body = {
    servicePointGuid,   
    queueGuid,
  };
  const response = await axiosInstanceServicePoint.post<QueueItem>('/ReactivateQueue',body)
  return response.data 
}

export async function ReactivateAndCallQueueApi(servicePointGuid: string, queueGuid: string): Promise<QueueItem> {
   const body = {
    servicePointGuid,   
    queueGuid,
  };
  const response = await axiosInstanceServicePoint.post<QueueItem>('/ReactivateAndCallQueue',body)
  return response.data 
}

export async function fetchMissQueueApi(guid: string): Promise<QueueItem[]>{
  const response = await axiosInstanceServicePoint.get<QueueItem[]>(`/GetMissQueueList/${guid}`);
    return response.data; 
  
}

export async function fetchEndedQueueApi(guid: string): Promise<QueueItem[]>{
  const response = await axiosInstanceServicePoint.get<QueueItem[]>(`/GetEndedQueueList/${guid}`);
    return response.data; 
  
}

export async function EditRemarkApi(servicePointGuid: string, queueGuid: string, remarked? : string): Promise<CreateQueueD> {
  const body ={
    servicePointGuid,
    queueGuid,
    remarks:remarked || '',
  };
   const response = await axiosInstanceServicePoint.put<CreateQueueD>('/EditQueueRemarks', body);
  return response.data;
}

export async function SearchQueueApi(queueNumber: string): Promise<SearchQueueRespond[]> {
  const response = await axiosInstanceServicePoint.get<SearchQueueRespond[]>(
    `/SearchQueues?queueNumberFilter=${queueNumber}`
  );
  return response.data;
}