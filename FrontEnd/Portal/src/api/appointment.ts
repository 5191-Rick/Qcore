import { axiosInstanceAppointment } from "./axiosInstance";
import { AppointmentSettingResponse, AppointmentGlobalSettingRequest,AppointmentServiceSettingRequest} from "../types/Appointment";

export async function getGlobalAppointmentSettingApi(): Promise<AppointmentSettingResponse> {
  const response = await axiosInstanceAppointment.get<AppointmentSettingResponse>('/GetFromGlobal');
  return response.data;
}

export async function getAppointmentFromServiceApi(serviceGuid: string): Promise<AppointmentSettingResponse> {
  const response = await axiosInstanceAppointment.get<AppointmentSettingResponse>(`/GetFromService?serviceGuid=${serviceGuid}`);
  return response.data;
}

export async function EditAppointmentGlobalSettingApi(request: AppointmentGlobalSettingRequest): Promise<AppointmentSettingResponse> {
    const response = await axiosInstanceAppointment.put<AppointmentSettingResponse>('/EditGlobal', request); 
    return response.data;
}

export async function EditAppointmentServiceSettingApi(request: AppointmentServiceSettingRequest): Promise<AppointmentSettingResponse> {
    const response = await axiosInstanceAppointment.put<AppointmentSettingResponse>('/EditService', request); 
    return response.data;
}

export async function DeleteAppointmentServiceApi(serviceGuid: string): Promise<boolean> {
  const response = await axiosInstanceAppointment.delete<boolean>(`/DeleteFromService/${serviceGuid}`);
  return response.data; 
}
