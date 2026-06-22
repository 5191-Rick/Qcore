import { axiosInstanceEKiosk,axiosInstanceEticket } from './axiosInstance';
import { EKioskSecretKey, EKioskService, EticketRespond} from '../types/EKiosk';


export async function createQueueApi(serviceGuid: string, jwtToken: string): Promise<string> {
  const response = await axiosInstanceEKiosk.post<string>('/CreateQueue',{serviceGuid},{
    headers: {
       'EKiosk-Jwt': jwtToken,
    }
  })
  return response.data;
}

export async function getSecretKeyApi(code: string): Promise<EKioskSecretKey> {
  const response = await axiosInstanceEKiosk.get<EKioskSecretKey>('/GetSecretKey', {
    headers: {
      'EKiosk-Code': code,
    } 
  });
  return response.data;
}


export async function generateJwtTokenApi(guid: string, totp: string): Promise<string> {
  const response = await axiosInstanceEKiosk.post<string>('/GenerateJwtToken',
    { totp: totp,
      kioskGuid: guid
    }
    
  );
  return response.data;
}

export async function getServiceListApi(jwtToken: string): Promise<EKioskService[]> {
  const response = await axiosInstanceEKiosk.get<EKioskService[]>('/GetServiceList', {
    headers: {
      'EKiosk-Jwt': jwtToken,
    }
  });
  return response.data;
}

export async function getETicketApi(jwtToken: string): Promise<EticketRespond>{
  const response = await axiosInstanceEticket.get<EticketRespond>('/GetQueueDetail',{
    headers:{
      'ETicket-Jwt': jwtToken,
    }
  });
  return response.data; 
}

export async function fetchETicketJwtApi(queueGuid: string): Promise<string> {
    const response = await axiosInstanceEticket.get<string>('/GetEticketJwt', {params: {queueGuid}});
    return response.data;
}

export async function fetchHasActiveETicketApi(jwtToken: string): Promise<boolean> {
    const response = await axiosInstanceEticket.get<boolean>('/HasActiveEticket', {
        headers: {
            'ETicket-Jwt': jwtToken 
        }
    });
    return response.data;
}
