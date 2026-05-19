export interface RequestOtpResponse{ 
    guid: string 
    prefix: string
    tries: number
    maxTries: number
}

export interface VerifyOtpResponse{
    alreadyHasActiveAppointment: boolean;
    appointmentJwt: string;
    alreadyHasActiveRegisterAppointment: boolean;
    registerAppointmentJwt: string; 
}

export interface AppointmentDetailsResponse{
  guid: string;
  clientContact: string
  serviceName: string
  timeslot: string
  createdTimestamp: string
  canCheckInNow: boolean
  hasCheckedIn: boolean
  checkedInTimestamp: string 
}


export interface AppointmentServiceListResponse{
    guid: string
    name: string
}


export interface OpenAppointmentListResponse {
  startDateRange: string
  endDateRange: string
  openTimeSlotDates: {
    date: string
    openTimeSlots: {
      timestamp: string
      availableSlots: number
    }[];
  }[];
} 

export interface AppointmentDetailsResponse{
    guid: string
    clientContact: string
    serviceName:string
    timeslot: string
    hasCheckedIn: boolean
    canBeCanceled: boolean 
    isCanceled: boolean
    checkedInTime: Date
    canCheckInNow: boolean
    isLateForAppointment: boolean
}

export interface QueueDetails{
  guid: string,
  queueNumber: string;
  servicePointName: string;
  service:{
    name: string 
    guid: string
  }
}

export interface EticketRespond{
  guid: string,
  queueNumber: string;
  createTime: number;
  servingTime: number;
  endTime: number;
  statusName: string;
  currentPosition: number;
  statusId: number;
  servicePointName: string;
  service:{
    name: string 
    guid: string
  }
}

export interface CreateReservationResponse{
  guid: string,
  clientContact: string;
  serviceName:string;
  timeslot: string;
  expiryTime: string;
  isExpired: boolean;
}

export interface CreateEditReservationResponse{
  guid: string,
  clientContact: string;
  serviceName:string;
  timeslot: string;
  expiryTime: string;
  isExpired: boolean;
}