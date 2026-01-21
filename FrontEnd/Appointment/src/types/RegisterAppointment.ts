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

export interface AppointmentResponse{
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
    guid: string;
    name: string;
}


export interface OpenAppointmentListResponse {
  startDateRange: string;
  endDateRange: string;
  openTimeSlotDates: {
    date: string;
    openTimeSlots: {
      timestamp: string;
      availableSlots: number;
    }[];
  }[];
}
