import { ServicePoint, TypeofServices } from '../types/Queue';
import { QueueAuditReportData, QueueReportByDateReport, QueueReportByServicePointReport, QueueReportByServiceReport, QueueReportByUserReport, AppointmentReportDto } from '../types/Report';
import { UserContextType } from '../types/UserContext';
import { axiosInstanceReport } from './axiosInstance';

export async function fetchServicePointModulesApi(): Promise<ServicePoint[]> {
  const response = await axiosInstanceReport.get<ServicePoint[]>('/GetServicePointList');
  return response.data;
}

//Deposit or Insurance    
export async function fetchServicesTypeApi(): Promise<TypeofServices[]>{
  const response= await axiosInstanceReport.get<TypeofServices[]>('/GetServiceList');
  return response.data;
}

export async function fetchUsersApi(): Promise<UserContextType[]>{
  const response= await axiosInstanceReport.get<UserContextType[]>('/GetUserList');
  return response.data;
}

export function getDateOnlyString(date: Date): string {
  return date.getFullYear() + "-" + ("0" + (date.getMonth() + 1)).slice(-2) + "-" + ("0" + date.getDate()).slice(-2);
}

//new helper function to make dateformat to be consistent
export const getDateTimeString = (
  date: Date | string | null | undefined,
  use12Hour: boolean = false
): string => {
  if (!date) return "-";

  const d = new Date(date);
  if (isNaN(d.getTime())) return "";

  const year = d.getFullYear();
  const month = String(d.getMonth() + 1).padStart(2, "0");
  const day = String(d.getDate()).padStart(2, "0");

  let hours = d.getHours();
  const minutes = String(d.getMinutes()).padStart(2, "0");
  const seconds = String(d.getSeconds()).padStart(2, "0");

  if (use12Hour) {
    const ampm = hours >= 12 ? "PM" : "AM";
    hours = hours % 12 || 12;
    return `${year}-${month}-${day} ${hours}:${minutes}:${seconds} ${ampm}`;
  }

  return `${year}-${month}-${day} ${String(hours).padStart(2, "0")}:${minutes}:${seconds}`;
};

export async function GetQueueReportByServiceWaitingTimeApi(
  startDate: Date,
  endDate: Date,
  serviceGuids: string[]
): Promise<QueueReportByServiceReport> {
  const body = {
    startDate: getDateOnlyString(startDate), 
    endDate: getDateOnlyString(endDate), 
    serviceList: serviceGuids,
  };

  const response = await axiosInstanceReport.post<QueueReportByServiceReport>(
    '/GetQueueReportByServiceWithWaitingTime',
    body
  );
  return response.data;
}

export async function GetQueueReportByServiceServingTimeApi(startDate: Date, endDate: Date, serviceGuids: string[]): Promise<QueueReportByServiceReport> {
  const body = {
    startDate: getDateOnlyString(startDate), 
    endDate: getDateOnlyString(endDate), 
    serviceList: serviceGuids,
  };
  const response = await axiosInstanceReport.post<QueueReportByServiceReport>('/GetQueueReportByServiceWithServingTime',body)
  return response.data 
}

export async function GetExcelByServiceWaitingTimeApi(
  startDate: Date,
  endDate: Date,
  serviceGuids: string[]
): Promise<File> {
  const body = {
    startDate: getDateOnlyString(startDate), 
    endDate: getDateOnlyString(endDate), 
    serviceList: serviceGuids,
  };

  const response = await axiosInstanceReport.post<File>(
    '/GetExcelByServiceWithWaitingTime',
    body,
    { responseType: 'blob' }
  );

  let fileName = 'QueueReportByServiceWithWaitingTime.xlsx';
  const disposition = response.headers['content-disposition'];
  if (disposition && disposition.indexOf('attachment') !== -1) {
    var filenameRegex = /filename[^;=\n]*=((['"]).*?\2|[^;\n]*)/;
    var matches = filenameRegex.exec(disposition);
    if (matches != null && matches[1]) {
      fileName = matches[1].replace(/['"]/g, '');
    }
  }

  const result = response.data;
  CreateDownloadPopup(result, fileName);

  return response.data;
}

export async function GetExcelByServiceServingTimeApi(
  startDate: Date,
  endDate: Date,
  serviceGuids: string[]
): Promise<File> {
  const body = {
    startDate: getDateOnlyString(startDate), 
    endDate: getDateOnlyString(endDate), 
    serviceList: serviceGuids,
  };

  const response = await axiosInstanceReport.post<File>(
    '/GetExcelByServiceWithServingTime',
    body,
    { responseType: 'blob' }
  );

  let fileName = 'QueueReportByServiceWithServingTime.xlsx';
  const disposition = response.headers['content-disposition'];
  if (disposition && disposition.indexOf('attachment') !== -1) {
    var filenameRegex = /filename[^;=\n]*=((['"]).*?\2|[^;\n]*)/;
    var matches = filenameRegex.exec(disposition);
    if (matches != null && matches[1]) {
      fileName = matches[1].replace(/['"]/g, '');
    }
  }

  const result = response.data;
  CreateDownloadPopup(result, fileName);

  return response.data;
}

export async function GetQueueReportByServicePointWaitingTimeApi(
  startDate: Date,
  endDate: Date,
  servicePointGuids: string[]
): Promise<QueueReportByServicePointReport> {
  const body = {
    startDate: getDateOnlyString(startDate), 
    endDate: getDateOnlyString(endDate), 
    servicePointList: servicePointGuids,
  };

  const response = await axiosInstanceReport.post<QueueReportByServicePointReport>(
    '/GetQueueReportByServicePointWithWaitingTime',
    body
  );
  return response.data;
}

export async function GetQueueReportByServicePointServingTimeApi(startDate: Date, endDate: Date, servicePointGuids: string[]): Promise<QueueReportByServicePointReport> {
  const body = {
    startDate: getDateOnlyString(startDate), 
    endDate: getDateOnlyString(endDate), 
    servicePointList: servicePointGuids,
  };
  const response = await axiosInstanceReport.post<QueueReportByServicePointReport>('/GetQueueReportByServicePointWithServingTime',body)
  return response.data 
}

export async function GetExcelByServicePointWaitingTimeApi(
  startDate: Date,
  endDate: Date,
  servicePointGuids: string[]
): Promise<File> {
  const body = {
    startDate: getDateOnlyString(startDate), 
    endDate: getDateOnlyString(endDate), 
    servicePointList: servicePointGuids,
  };

  const response = await axiosInstanceReport.post<File>(
    '/GetExcelByServicePointWithWaitingTime',
    body,
    { responseType: 'blob' }
  );

  let fileName = 'QueueReportByServicePointWithWaitingTime.xlsx';
  const disposition = response.headers['content-disposition'];
  if (disposition && disposition.indexOf('attachment') !== -1) {
    var filenameRegex = /filename[^;=\n]*=((['"]).*?\2|[^;\n]*)/;
    var matches = filenameRegex.exec(disposition);
    if (matches != null && matches[1]) {
      fileName = matches[1].replace(/['"]/g, '');
    }
  }

  const result = response.data;
  CreateDownloadPopup(result, fileName);

  return response.data;
}

export async function GetExcelByServicePointServingTimeApi(
  startDate: Date,
  endDate: Date,
  servicePointGuids: string[]
): Promise<File> {
  const body = {
    startDate: getDateOnlyString(startDate), 
    endDate: getDateOnlyString(endDate), 
    servicePointList: servicePointGuids,
  };

  const response = await axiosInstanceReport.post<File>(
    '/GetExcelByServicePointWithServingTime',
    body,
    { responseType: 'blob' }
  );

  let fileName = 'QueueReportByServicePointWithServingTime.xlsx';
  const disposition = response.headers['content-disposition'];
  if (disposition && disposition.indexOf('attachment') !== -1) {
    var filenameRegex = /filename[^;=\n]*=((['"]).*?\2|[^;\n]*)/;
    var matches = filenameRegex.exec(disposition);
    if (matches != null && matches[1]) {
      fileName = matches[1].replace(/['"]/g, '');
    }
  }

  const result = response.data;
  CreateDownloadPopup(result, fileName);

  return response.data;
}

export async function GetQueueReportByUserWaitingTimeApi(
  startDate: Date,
  endDate: Date,
  userGuids: string[]
): Promise<QueueReportByUserReport> {
  const body = {
    startDate: getDateOnlyString(startDate), 
    endDate: getDateOnlyString(endDate), 
    userList: userGuids,
  };

  const response = await axiosInstanceReport.post<QueueReportByUserReport>(
    '/GetQueueReportByUserWithWaitingTime',
    body
  );
  return response.data;
}

export async function GetQueueReportByUserServingTimeApi(startDate: Date, endDate: Date, userGuids: string[]): Promise<QueueReportByUserReport> {
  const body = {
    startDate: getDateOnlyString(startDate), 
    endDate: getDateOnlyString(endDate), 
    userList: userGuids,
  };
  const response = await axiosInstanceReport.post<QueueReportByUserReport>('/GetQueueReportByUserWithServingTime',body)
  return response.data 
}

export async function GetExcelByUserWaitingTimeApi(
  startDate: Date,
  endDate: Date,
  userGuids: string[]
): Promise<File> {
  const body = {
    startDate: getDateOnlyString(startDate), 
    endDate: getDateOnlyString(endDate), 
    userList: userGuids,
  };

  const response = await axiosInstanceReport.post<File>(
    '/GetExcelByUserWithWaitingTime',
    body,
    { responseType: 'blob' }
  );

  let fileName = 'QueueReportByUserWithWaitingTime.xlsx';
  const disposition = response.headers['content-disposition'];
  if (disposition && disposition.indexOf('attachment') !== -1) {
    var filenameRegex = /filename[^;=\n]*=((['"]).*?\2|[^;\n]*)/;
    var matches = filenameRegex.exec(disposition);
    if (matches != null && matches[1]) {
      fileName = matches[1].replace(/['"]/g, '');
    }
  }

  const result = response.data;
  CreateDownloadPopup(result, fileName);

  return response.data;
}

export async function GetExcelByUserServingTimeApi(
  startDate: Date,
  endDate: Date,
  userGuids: string[]
): Promise<File> {
  const body = {
    startDate: getDateOnlyString(startDate), 
    endDate: getDateOnlyString(endDate), 
    userList: userGuids,
  };

  const response = await axiosInstanceReport.post<File>(
    '/GetExcelByUserWithServingTime',
    body,
    { responseType: 'blob' }
  );

  let fileName = 'QueueReportByUserWithServingTime.xlsx';
  const disposition = response.headers['content-disposition'];
  if (disposition && disposition.indexOf('attachment') !== -1) {
    var filenameRegex = /filename[^;=\n]*=((['"]).*?\2|[^;\n]*)/;
    var matches = filenameRegex.exec(disposition);
    if (matches != null && matches[1]) {
      fileName = matches[1].replace(/['"]/g, '');
    }
  }

  const result = response.data;
  CreateDownloadPopup(result, fileName);

  return response.data;
}

export async function GetQueueReportByDateWaitingTimeApi(
  startDate: Date,
  endDate: Date,
): Promise<QueueReportByDateReport> {
  const body = {
    startDate: getDateOnlyString(startDate), 
    endDate: getDateOnlyString(endDate), 
  };

  const response = await axiosInstanceReport.post<QueueReportByDateReport>(
    '/GetQueueReportByDateWithWaitingTime',
    body
  );
  return response.data;
}

export async function GetQueueReportByDateServingTimeApi(startDate: Date, endDate: Date): Promise<QueueReportByDateReport> {
  const body = {
    startDate: getDateOnlyString(startDate), 
    endDate: getDateOnlyString(endDate), 
  };
  const response = await axiosInstanceReport.post<QueueReportByDateReport>('/GetQueueReportByDateWithServingTime',body)
  return response.data 
}

export async function GetExcelByDateWaitingTimeApi(
  startDate: Date,
  endDate: Date,
): Promise<File> {
  const body = {
    startDate: getDateOnlyString(startDate), 
    endDate: getDateOnlyString(endDate), 
  };

  const response = await axiosInstanceReport.post<File>(
    '/GetExcelByDateWithWaitingTime',
    body,
    { responseType: 'blob' }
  );

  let fileName = 'QueueReportByDateWithWaitingTime.xlsx';
  const disposition = response.headers['content-disposition'];
  if (disposition && disposition.indexOf('attachment') !== -1) {
    var filenameRegex = /filename[^;=\n]*=((['"]).*?\2|[^;\n]*)/;
    var matches = filenameRegex.exec(disposition);
    if (matches != null && matches[1]) {
      fileName = matches[1].replace(/['"]/g, '');
    }
  }

  const result = response.data;
  CreateDownloadPopup(result, fileName);

  return response.data;
}

export async function GetExcelByDateServingTimeApi(
  startDate: Date,
  endDate: Date,
): Promise<File> {
  const body = {
    startDate: getDateOnlyString(startDate), 
    endDate: getDateOnlyString(endDate), 
  };

  const response = await axiosInstanceReport.post<File>(
    '/GetExcelByDateWithServingTime',
    body,
    { responseType: 'blob' }
  );

  let fileName = 'QueueReportByDateWithServingTime.xlsx';
  const disposition = response.headers['content-disposition'];
  if (disposition && disposition.indexOf('attachment') !== -1) {
    var filenameRegex = /filename[^;=\n]*=((['"]).*?\2|[^;\n]*)/;
    var matches = filenameRegex.exec(disposition);
    if (matches != null && matches[1]) {
      fileName = matches[1].replace(/['"]/g, '');
    }
  }

  const result = response.data;
  CreateDownloadPopup(result, fileName);

  return response.data;
}

export async function GetQueueAuditReportApi(
  startDate: Date,
  endDate: Date,
): Promise<QueueAuditReportData> {
  const body = {
    startDate: getDateOnlyString(startDate), 
    endDate: getDateOnlyString(endDate), 
  };

  const response = await axiosInstanceReport.post<QueueAuditReportData>(
    '/GetQueueAuditReport',
    body
  );
  return response.data;
}

export async function GetQueueAuditExcelApi(
  startDate: Date,
  endDate: Date,
): Promise<File> {
  const body = {
    startDate: getDateOnlyString(startDate), 
    endDate: getDateOnlyString(endDate), 
  };

  const response = await axiosInstanceReport.post<File>(
    '/GetExcelAuditReport',
    body,
    { responseType: 'blob' }
  );

  let fileName = 'QueueAuditReport.xlsx';
  const disposition = response.headers['content-disposition'];
  if (disposition && disposition.indexOf('attachment') !== -1) {
    var filenameRegex = /filename[^;=\n]*=((['"]).*?\2|[^;\n]*)/;
    var matches = filenameRegex.exec(disposition);
    if (matches != null && matches[1]) {
      fileName = matches[1].replace(/['"]/g, '');
    }
  }

  const result = response.data;
  CreateDownloadPopup(result, fileName);

  return response.data;
}


export function CreateDownloadPopup(datablob: any, fileName: string): void{
    const href = URL.createObjectURL(datablob);

    // create "a" HTML element with href to file & click
    const link = document.createElement('a');
    link.href = href;
    link.setAttribute('download', fileName); //or any other extension
    document.body.appendChild(link);
    link.click();

    // clean up "a" element & remove ObjectURL
    document.body.removeChild(link);
    URL.revokeObjectURL(href);
}

export async function GetAppointmentReportApi(
  startDate: Date,
  endDate: Date,
  serviceList: string[],
  contactFilter: string
): Promise<AppointmentReportDto> {

  const body = {
    startDate: getDateOnlyString(startDate),
    endDate: getDateOnlyString(endDate),
    serviceList,
    contactFilter
  };

  const response = await axiosInstanceReport.post<AppointmentReportDto>(
    '/GetAppointmentReport',
    body
  );

  return response.data;
}

export async function GetAppointmentReportExcelApi(
  startDate: Date,
  endDate: Date,
  serviceList: string[],
  contactFilter: string
): Promise<File> {
  const body = {
    startDate: getDateOnlyString(startDate),
    endDate: getDateOnlyString(endDate),
    serviceList,
    contactFilter
  };

  const response = await axiosInstanceReport.post<File>(
    '/GetExcelAppointmentReport',
    body,
    { responseType: 'blob' }
  );

  let fileName = 'AppointmentReport.xlsx';
  const disposition = response.headers['content-disposition'];
  if (disposition && disposition.indexOf('attachment') !== -1) {
    var filenameRegex = /filename[^;=\n]*=((['"]).*?\2|[^;\n]*)/;
    var matches = filenameRegex.exec(disposition);
    if (matches != null && matches[1]) {
      fileName = matches[1].replace(/['"]/g, '');
    }
  }

  const result = response.data;
  CreateDownloadPopup(result, fileName);

  return response.data;
}


