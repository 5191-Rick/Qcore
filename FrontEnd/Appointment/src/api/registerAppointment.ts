import { axiosInstanceAppointment } from './axiosInstance';
import {RequestOtpResponse, AppointmentServiceListResponse, OpenAppointmentListResponse,AppointmentDetailsResponse,QueueDetails, CreateReservationResponse, CreateEditReservationResponse} from '../types/RegisterAppointment';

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


export async function getActiveAppointmentsApi(jwtToken: string): Promise<AppointmentDetailsResponse[]> {
  const response = await axiosInstanceAppointment.get<AppointmentDetailsResponse[]>('/GetActiveAppointments', 
    {
    headers: {
      'Manage-Appointment-Jwt': jwtToken,
    }}
  );  
  return response.data;
}

export async function cancelAppointmentApi(jwtToken:string): Promise<null>{
 
  const response = await axiosInstanceAppointment.post<null>('/CancelAppointment',{},
    {
      headers: {
        'Appointment-Jwt': jwtToken,
      } 
    }
  );
  return response.data;
}


export async function getAppointmentJwt(apptGuid: string): Promise<string> {
  const response = await axiosInstanceAppointment.get<string>('/GetAppointmentJwt', 
    {
      params: {
        apptGuid: apptGuid, 
      }
    }
  );  
  return response.data;
}

export async function getAppointmentDetailsViaJwtApi(jwtToken:string): Promise<AppointmentDetailsResponse>{
  const response = await axiosInstanceAppointment.get<AppointmentDetailsResponse>('/GetAppointmentDetails',
    {
      headers: {
        'Appointment-Jwt': jwtToken,
      }
    }
  );
  return response.data;
}

export async function checkInAppointmentApiViaJwtApi(jwtToken:string): Promise<QueueDetails>{
  const response = await axiosInstanceAppointment.post<QueueDetails>('/CheckInAppointment',{},
    {
      headers: {
        'Appointment-Jwt': jwtToken,
      }
    }
  );
  return response.data;
}

export async function createReservationApi(jwtToken:string, serviceGuid:string, timeslot:string): Promise<CreateReservationResponse>{

  const response = await axiosInstanceAppointment.post<CreateReservationResponse>('/CreateReservation',
    { serviceGuid, timeslot },
    {
      headers: {
        'Manage-Appointment-Jwt': jwtToken,
      } 
    }
  );
  return response.data;
} 

export async function getReservationDetailsApi(jwtToken:string,reservationGuid:string): Promise<CreateReservationResponse>{

  const response = await axiosInstanceAppointment.post<CreateReservationResponse>(`/GetReservationDetails?reservationGuid=${reservationGuid}`,{},
    {
      headers: {
        'Manage-Appointment-Jwt': jwtToken,
      } 
    }
  );
  return response.data;
} 

export async function confirmReservationApi(jwtToken:string,reservationGuid:string): Promise<AppointmentDetailsResponse>{

  const response = await axiosInstanceAppointment.post<AppointmentDetailsResponse>(`/ConfirmReservation?reservationGuid=${reservationGuid}`,{},
    {
      headers: {
        'Manage-Appointment-Jwt': jwtToken,
      } 
    }
  );
  return response.data;
} 

export async function createEditReservationApi(jwtToken: string, appointmentGuid: string, serviceGuid:string, timeslot:string): Promise<CreateEditReservationResponse> {
  const response = await axiosInstanceAppointment.post<CreateReservationResponse>(`/CreateEditReservation`,
    { appointmentGuid, serviceGuid, timeslot },
    {
      headers: {
        'Manage-Appointment-Jwt': jwtToken,
      }
    }  
  );
  return response.data;
}