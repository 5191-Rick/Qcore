import axios from 'axios';
import { config } from '../config';

const defaultHeaders = {
  'Content-Type': 'application/json',
};

export const axiosInstance = axios.create({
});

export const axiosInstanceAppointment= axios.create({
  baseURL: `${config.apiUrl}/api/Appointment/`,
  headers: defaultHeaders,
  withCredentials: true,
})

export default axiosInstance;
