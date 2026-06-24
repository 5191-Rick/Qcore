import axios from 'axios';
import { toast } from 'react-toastify';
import { config } from '../config';

const defaultHeaders = {
  'Content-Type': 'application/json',
};

//correct approach, only redirect to landing page on 401 error.
/* function handleErrorResponse(error: any) {
  // Prevent crash if no response
  if (!error.response) {
    toast.error('Network error.');
    return Promise.reject(error);
  }
  // Appointment JWT expired / invalid
  if (error.response.status === 401) {
    toast.error('Your session has expired. Please verify again.');
    // Clear stored tokens
    localStorage.removeItem('RegisterAppointmentToken');
    sessionStorage.removeItem('appointmentGuid');

    // Redirect to very first landing page after setTimeout
    setTimeout(() => {
      window.location.href = '/Appointment/';
    }, 1500);
    //window.location.href = '/Appointment/';

    return Promise.reject(error);
  }

  else if (error.response.status === 403) {
    window.location.href = '/select-module';
  } 

  else {
    console.log(error);

    toast.error(
      error.response?.data?.detail ||
      error.response?.data?.message ||
      'Something went wrong.',
      { autoClose: 10000 }
    );
  }

  return Promise.reject(error);
} */

//change on front end only, redirect to landing page on any error, not just 401.
function handleErrorResponse(error: any) {

  // Prevent crash if no response
  if (!error.response) {
    toast.error('Network error.');
    return Promise.reject(error);
  }

  const errorMessage =
    error.response?.data?.detail ||
    error.response?.data?.message ||
    error.message ||
    '';

  // Detect error messages for expired JWT 
  const isJwtExpired =
    error.response.status === 401 ||
    errorMessage.includes('IDX10223') ||
    errorMessage.includes('token is expired') ||
    errorMessage.includes('Lifetime validation failed');

  if (isJwtExpired) {

    toast.dismiss();

    toast.error('Your session has expired. Please verify again.');

    localStorage.removeItem('RegisterAppointmentToken');
    sessionStorage.removeItem('appointmentGuid');

    setTimeout(() => {
      window.location.href = '/Appointment/';
    }, 1500);

    return Promise.reject(error);
  }

  console.log(error);

  toast.error(
    errorMessage || 'Something went wrong.',
    { autoClose: 10000 }
  );

  return Promise.reject(error);
}

/* function handleErrorResponse(error: any) {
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
} */

export const axiosInstance = axios.create({
});

export const axiosInstanceAppointment= axios.create({
  baseURL: `${config.apiUrl}/api/Appointment/`,
  headers: defaultHeaders,
  withCredentials: false,
})

export const axiosInstanceEticket= axios.create({
  baseURL: `${config.apiUrl}/api/ETicket/`,
  headers: defaultHeaders,
  withCredentials: true,
});

// Add interceptor to Appointment APIs
axiosInstanceAppointment.interceptors.response.use(
  response => response,
  error => handleErrorResponse(error)
);

axiosInstanceEticket.interceptors.response.use(
  response => { return response; }, 
  error => handleErrorResponse(error)
);

export default axiosInstance;
