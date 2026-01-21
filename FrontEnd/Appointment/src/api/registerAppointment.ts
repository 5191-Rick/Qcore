import { axiosInstanceAppointment } from './axiosInstance';
import {RequestOtpResponse, AppointmentServiceListResponse, OpenAppointmentListResponse,AppointmentDetailsResponse } from '../types/RegisterAppointment';

export async function requestOtpApi(contact: string): Promise<RequestOtpResponse> {
  const response = await axiosInstanceAppointment.post<RequestOtpResponse>('/RequestOtp', 
    {
      contact
    }
  );  
  return response.data;
}

export async function verifyOtpApi(otpGuid: string, otp: string): Promise<string> {
  const body = {
    otp,
    otpGuid
  }
  const response = await axiosInstanceAppointment.post<string>('/VerifyOtp', body);
  return response.data;
}

export async function resendOtpApi(otpguid: string): Promise<RequestOtpResponse> {
  const response = await axiosInstanceAppointment.post<RequestOtpResponse>(
    `/ResendOtp?guid=${otpguid}`, 
    {}  
  );  
  return response.data;
}

export async function getAppointmentServiceListApi(jwtToken: string): Promise<AppointmentServiceListResponse[]> {
  const response = await axiosInstanceAppointment.get<AppointmentServiceListResponse[]>('/GetAppointmentServiceList', 
    {
    headers: {
      'Manage-Appointment-Jwt': jwtToken,
    }}
  );    
  return response.data;
}

export async function selectServiceApi(jwtToken: string, serviceGuid: string): Promise<AppointmentDetailsResponse> {
  const response = await axiosInstanceAppointment.post<AppointmentDetailsResponse>('/SelectService', 
    {serviceGuid},{
    headers: {
      'Register-Appointment-Jwt': jwtToken,
    }}
  );  
  return response.data;
}

export async function getOpenAppointmentListApi(jwtToken: string, serviceGuid:string ): Promise<OpenAppointmentListResponse> {
  const response =
    await axiosInstanceAppointment.get<OpenAppointmentListResponse>('/GetOpenAppointmentList',
      {
        params:{
          serviceGuid,
        },
        headers: {
          'Manage-Appointment-Jwt': jwtToken,
        },
      }
    );
    return response.data;
}


export async function confirmAppointmentApi(jwtToken:string,serviceGuid:string, timeslot:string): Promise<AppointmentDetailsResponse>{

  const response = await axiosInstanceAppointment.post<AppointmentDetailsResponse>('/ConfirmAppointment',
    { serviceGuid, timeslot },
    {
      headers: {
        'Manage-Appointment-Jwt': jwtToken,
      } 
    }
  );
  return response.data;
}

export async function getAppointmentDetailsApi(jwtToken:string): Promise<AppointmentDetailsResponse>{
  const response = await axiosInstanceAppointment.get<AppointmentDetailsResponse>('/GetConfirmAppointmentDetails',
    {
      headers: {
        'Register-Appointment-Jwt': jwtToken,
      }
    }
  );
  return response.data;
}

//response is unsure need review this again 
export async function getActiveAppointmentsApi(jwtToken: string): Promise<AppointmentServiceListResponse[]> {
  const response = await axiosInstanceAppointment.get<AppointmentServiceListResponse[]>('/GetActiveAppointments', 
    {
    headers: {
      'Manage-Appointment-Jwt': jwtToken,
    }}
  );  
  return response.data;
}




