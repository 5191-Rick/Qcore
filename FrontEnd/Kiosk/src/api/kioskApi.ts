import { axiosInstanceKiosk } from './axiosInstance';
import { KioskCreate,KioskResponse,KioskService,KioskGetQueuePosition } from '../types/Queue';
import { KioskSecretKey} from '../types/Kiosk';



export async function KioskCreateQueueApi(kioskGuid: string, serviceGuid: string): Promise<KioskCreate> {
    const body = {
    kioskGuid, 
    serviceGuid,
  };
  const response = await axiosInstanceKiosk.post<KioskCreate>('/CreateQueue', body);
  return response.data;
}


export async function fetchQueuePosition(queueNumber: string): Promise<KioskGetQueuePosition>{
  const response = await axiosInstanceKiosk.get<KioskGetQueuePosition>(`/GetQueuePosition/${queueNumber}`);
  return response.data;

}

export async function fetchKiosk(guid: string): Promise<KioskService | KioskService[]> {
  const response = await axiosInstanceKiosk.get<KioskService | KioskService[]>(`/GetServiceList/${guid}`);
  return response.data;
}

export async function fetchKioskListApi(): Promise<KioskResponse[]> {
  const response = await axiosInstanceKiosk.get<KioskResponse[]>('/GetList');
  return response.data;
}

export async function getSecretKeyApi(code: string): Promise<KioskSecretKey> {
  const response = await axiosInstanceKiosk.get<KioskSecretKey>('/GetSecretKey', {
    headers: {
      'Kiosk-Code': code,
    } 
  });
  return response.data;
}

export interface KioskCreateQueueRequest {
  kioskGuid: string;
  serviceGuid: string;
}

  