import axios from 'axios';
import { toast } from 'react-toastify';
import { config } from '../config';

const defaultHeaders = {
  'Content-Type': 'application/json',
};

function handleErrorResponse(error: any) {
  if (error.response.status === 401) {
    window.location.href = '/login';
  }
  else if (error.response.status === 403) {
    window.location.href = '/select-module';
  }
  else {
    console.log(error);
    toast.error(error.response.data.detail, {autoClose: 10000});
  }

   return Promise.reject(error); 
}

export const axiosInstance = axios.create({
  baseURL: `${config.apiUrl}/api/Qcore/`,
  headers: defaultHeaders,
  withCredentials: true,
});
axiosInstance.interceptors.response.use(response => { return response; }, error => handleErrorResponse(error));

export const axiosInstanceAuth = axios.create({
  baseURL: `${config.apiUrl}/account/`,
  headers: defaultHeaders,
  withCredentials: true,
});
//axiosInstanceAuth.interceptors.response.use(response => { return response; }, error => handleErrorResponse(error));

export const axiosInstanceServicePoint = axios.create({
  baseURL: `${config.apiUrl}/api/ServicePoint/`,
  headers: defaultHeaders,
  withCredentials: true,
});
axiosInstanceServicePoint.interceptors.response.use(response => { return response; }, error => handleErrorResponse(error));

export const axiosInstanceService = axios.create({
  baseURL: `${config.apiUrl}/api/Service/`,
  headers: defaultHeaders,
  withCredentials: true,
});
axiosInstanceService.interceptors.response.use(response => { return response; }, error => handleErrorResponse(error));

export const axiosInstanceDisplay = axios.create({
  baseURL: `${config.apiUrl}/api/Display/`,
  headers: defaultHeaders,
  withCredentials: true,
});
axiosInstanceDisplay.interceptors.response.use(response => { return response; }, error => handleErrorResponse(error));

export const axiosInstanceKiosk = axios.create({
  baseURL: `${config.apiUrl}/api/Kiosk/`,
  headers: defaultHeaders,
  withCredentials: true,
});
axiosInstanceKiosk.interceptors.response.use(response => { return response; }, error => handleErrorResponse(error));

export const axiosInstanceQcore= axios.create({
  baseURL: `${config.apiUrl}/api/QCore/`,
  headers: defaultHeaders,
  withCredentials: true,
})
axiosInstanceQcore.interceptors.response.use(response => { return response; }, error => handleErrorResponse(error));

export const axiosInstanceEKiosk= axios.create({
  baseURL: `${config.apiUrl}/api/EKiosk/`,
  headers: defaultHeaders,
  withCredentials: true,
})
axiosInstanceEKiosk.interceptors.response.use(response => { return response; }, error => handleErrorResponse(error));

export const axiosInstanceEticket= axios.create({
  baseURL: `${config.apiUrl}/api/ETicket/`,
  headers: defaultHeaders,
  withCredentials: true,
})
axiosInstanceEticket.interceptors.response.use(response => { return response; }, error => handleErrorResponse(error));

export const axiosInstanceUser=axios.create({
  baseURL: `${config.apiUrl}/api/User/`,
  headers: defaultHeaders,
  withCredentials: true,
})
axiosInstanceUser.interceptors.response.use(response => { return response; }, error => handleErrorResponse(error));


export const axiosInstanceGreeter=axios.create({
  baseURL: `${config.apiUrl}/api/Greeter/`,
  headers: defaultHeaders,
  withCredentials: true,
})
axiosInstanceGreeter.interceptors.response.use(response => { return response; }, error => handleErrorResponse(error));

export const axiosInstanceModuleSelect=axios.create({
  baseURL: `${config.apiUrl}/api/ModuleSelect/`,
  headers: defaultHeaders,
  withCredentials: true,
})
axiosInstanceModuleSelect.interceptors.response.use(response => { return response; }, error => handleErrorResponse(error));

export const axiosInstanceReport= axios.create({
  baseURL: `${config.apiUrl}/api/Report/`,
  headers: defaultHeaders,
  withCredentials: true,
})
axiosInstanceReport.interceptors.response.use(response => { return response; }, error => handleErrorResponse(error));

export const axiosInstanceAccount= axios.create({
  baseURL: `${config.apiUrl}/Account/`,
  headers: defaultHeaders,
  withCredentials: true,
})
axiosInstanceAccount.interceptors.response.use(response => { return response; }, error => handleErrorResponse(error));

export const axiosInstanceAppointment= axios.create({
  baseURL: `${config.apiUrl}/api/AppointmentSetting/`,
  headers: defaultHeaders,
  withCredentials: true,
})
axiosInstanceAppointment.interceptors.response.use(response => { return response; }, error => handleErrorResponse(error));

export const axiosInstanceMedia = axios.create({
  baseURL: `${config.apiUrl}/api/Media/`,
  headers: defaultHeaders,
  withCredentials: true,
});
axiosInstanceMedia.interceptors.response.use(response => { return response; }, error => handleErrorResponse(error));

export const axiosInstanceTimeZone= axios.create({
  baseURL: `${config.apiUrl}/api/TimeZone/`,
  headers: defaultHeaders,
  withCredentials: true,
})
axiosInstanceTimeZone.interceptors.response.use(response => { return response; }, error => handleErrorResponse(error));

export default axiosInstance;

