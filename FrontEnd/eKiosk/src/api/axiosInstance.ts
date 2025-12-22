import axios from 'axios';

const defaultHeaders = {
  'Content-Type': 'application/json',
};

export const axiosInstance = axios.create({
  baseURL: `${import.meta.env.VITE_API_BASE_URL || ''}/api/Qcore/`,
  headers: defaultHeaders,
  withCredentials: true,
});

export const axiosInstanceKiosk = axios.create({
  baseURL: `${import.meta.env.VITE_API_BASE_URL || ''}/api/Kiosk/`,
  headers: defaultHeaders,
  withCredentials: true,
});



export const axiosInstanceEKiosk= axios.create({
  baseURL: `${import.meta.env.VITE_API_BASE_URL || ''}/api/EKiosk/`,
  headers: defaultHeaders,
  withCredentials: true,
})

export const axiosInstanceEticket= axios.create({
  baseURL: `${import.meta.env.VITE_API_BASE_URL || ''}/api/ETicket/`,
  headers: defaultHeaders,
  withCredentials: true,
})



export default axiosInstance;
