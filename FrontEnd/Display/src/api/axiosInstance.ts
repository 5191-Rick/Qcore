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

export const axiosInstanceAuth = axios.create({
  baseURL: `${config.apiUrl}/account/`,
  headers: defaultHeaders,
  withCredentials: true,
});

export const axiosInstanceServicePoint = axios.create({
  baseURL: `${config.apiUrl}/api/ServicePoint/`,
  headers: defaultHeaders,
  withCredentials: true,
});

export const axiosInstanceService = axios.create({
  baseURL: `${config.apiUrl}/api/Service/`,
  headers: defaultHeaders,
  withCredentials: true,
});

export const axiosInstanceDisplay = axios.create({
  baseURL: `${config.apiUrl}/api/Display/`,
  headers: defaultHeaders,
  withCredentials: true,
});

export const axiosInstanceKiosk = axios.create({
  baseURL: `${config.apiUrl}/api/Kiosk/`,
  headers: defaultHeaders,
  withCredentials: true,
});

export const axiosInstanceQcore= axios.create({
  baseURL: `${config.apiUrl}/api/QCore/`,
  headers: defaultHeaders,
  withCredentials: true,
})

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

export const axiosInstanceUser=axios.create({
  baseURL: `${config.apiUrl}/api/User/`,
  headers: defaultHeaders,
  withCredentials: true,
})

export const axiosInstanceGreeter=axios.create({
  baseURL: `${config.apiUrl}/api/Greeter/`,
  headers: defaultHeaders,
  withCredentials: true,
})

export const axiosInstanceModuleSelect=axios.create({
  baseURL: `${config.apiUrl}/api/ModuleSelect/`,
  headers: defaultHeaders,
  withCredentials: true,
})

export const axiosInstanceReport= axios.create({
  baseURL: `${config.apiUrl}/api/Report/`,
  headers: defaultHeaders,
  withCredentials: true,
})

export const axiosInstanceMedia = axios.create({
  baseURL: `${config.apiUrl}/api/Media/`,
  headers: defaultHeaders,
  withCredentials: true,
});

export default axiosInstance;
