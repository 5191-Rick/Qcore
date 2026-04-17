import axios from 'axios';
import { config } from '../config';

const defaultHeaders = {
  'Content-Type': 'application/json',
};

export const axiosInstance = axios.create({
  baseURL: `${config.apiUrl}/api/Qcore/`,
  headers: defaultHeaders,
  withCredentials: true,
});

export const axiosInstanceKiosk = axios.create({
  baseURL: `${config.apiUrl}/api/Kiosk/`,
  headers: defaultHeaders,
  withCredentials: true,
});

export const axiosInstancePrint = axios.create({
  baseURL: `${config.apiUrl}/api/Print/`,
  headers: defaultHeaders,
  withCredentials: true,
});

export const axiosInstanceEKiosk= axios.create({
  baseURL: `${config.apiUrl}/api/EKiosk/`,
  headers: defaultHeaders,
  withCredentials: true,
})

export const axiosInstanceEticket= axios.create({
  baseURL: `${config.apiUrl}/api/ETicket/`,
  headers: defaultHeaders,
  withCredentials: true,
})



export default axiosInstance;
