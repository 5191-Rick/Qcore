import axios from 'axios';

const defaultHeaders = {
  'Content-Type': 'application/json',
};

export const axiosInstance = axios.create({
  baseURL: `${import.meta.env.VITE_API_BASE_URL || ''}/api/Qcore/`,
  headers: defaultHeaders,
  withCredentials: true,
});

export const axiosInstanceAuth = axios.create({
  baseURL: `${import.meta.env.VITE_API_BASE_URL || ''}/account/`,
  headers: defaultHeaders,
  withCredentials: true,
});

export const axiosInstanceServicePoint = axios.create({
  baseURL: `${import.meta.env.VITE_API_BASE_URL || ''}/api/ServicePoint/`,
  headers: defaultHeaders,
  withCredentials: true,
});

export const axiosInstanceService = axios.create({
  baseURL: `${import.meta.env.VITE_API_BASE_URL || ''}/api/Service/`,
  headers: defaultHeaders,
  withCredentials: true,
});

export const axiosInstanceDisplay = axios.create({
  baseURL: `${import.meta.env.VITE_API_BASE_URL || ''}/api/Display/`,
  headers: defaultHeaders,
  withCredentials: true,
});

export const axiosInstanceKiosk = axios.create({
  baseURL: `${import.meta.env.VITE_API_BASE_URL || ''}/api/Kiosk/`,
  headers: defaultHeaders,
  withCredentials: true,
});

export const axiosInstanceQcore= axios.create({
  baseURL: `${import.meta.env.VITE_API_BASE_URL || ''}/api/QCore/`,
  headers: defaultHeaders,
  withCredentials: true,
})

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

export const axiosInstanceUser=axios.create({
  baseURL: `${import.meta.env.VITE_API_BASE_URL || ''}/api/User/`,
  headers: defaultHeaders,
  withCredentials: true,
})

export const axiosInstanceGreeter=axios.create({
  baseURL: `${import.meta.env.VITE_API_BASE_URL || ''}/api/Greeter/`,
  headers: defaultHeaders,
  withCredentials: true,
})

export const axiosInstanceModuleSelect=axios.create({
  baseURL: `${import.meta.env.VITE_API_BASE_URL || ''}/api/ModuleSelect/`,
  headers: defaultHeaders,
  withCredentials: true,
})

export const axiosInstanceReport= axios.create({
  baseURL: `${import.meta.env.VITE_API_BASE_URL || ''}/api/Report/`,
  headers: defaultHeaders,
  withCredentials: true,
})

export default axiosInstance;
