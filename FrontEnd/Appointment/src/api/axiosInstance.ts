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
});

export const axiosInstanceAppointment= axios.create({
  baseURL: `${config.apiUrl}/api/Appointment/`,
  headers: defaultHeaders,
  withCredentials: true,
})

export const axiosInstanceEticket= axios.create({
  baseURL: `${config.apiUrl}/api/ETicket/`,
  headers: defaultHeaders,
  withCredentials: true,
})
axiosInstanceEticket.interceptors.response.use(response => { return response; }, error => handleErrorResponse(error));

export default axiosInstance;
