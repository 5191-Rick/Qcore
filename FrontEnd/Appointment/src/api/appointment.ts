import { axiosInstanceAppointment} from './axiosInstance';
import {AppointmentDetailsResponse } from '../types/Appointment';


export async function getAppointmentJwt(apptGuid: string): Promise<string[]> {
  const response = await axiosInstanceAppointment.get<string[]>('/GetAppointmentJwt', 
    {
    headers: {
      'apptGuid': apptGuid,
    }}
  );  
  return response.data;
}

export async function getAppointmentDetailsApi(jwtToken:string): Promise<AppointmentDetailsResponse>{
  const response = await axiosInstanceAppointment.get<AppointmentDetailsResponse>('/GetAppointmentDetails',
    {
      headers: {
        'Appointment-Jwt': jwtToken,
      }
    }
  );
  return response.data;
}

export async function checkInAppointmentApi(jwtToken:string): Promise<AppointmentDetailsResponse>{
  const response = await axiosInstanceAppointment.post<AppointmentDetailsResponse>('/CheckInAppointment',
    {
      headers: {
        'Appointment-Jwt': jwtToken,
      }
    }
  );
  return response.data;
}