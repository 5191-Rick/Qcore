export interface QueueItem {
  
  guid: string;
  queueNumber: string;
  statusId: Number;
  statusName: string; 
  createTime: string;
  endTime: string;
  service: {
    name: string;
    guid: string; 
  };
  remarks:string;
}

export interface QueueRegistrationResponse{
    queueNumber: string;
}


export interface ServicePoint {
  guid: string;
  name: string; 
   mappedServices:{
    name:string 
    priority:number
  }
}

export interface TypeofServices {
  guid: string;
  name: string;
  queuePrefix: string
  queueStartRange: string
  queueEndRange: string
  allowAppointments: boolean
 
}

export interface CreateQueueD {
  queueNumber: string;
  guid: string;
  createTime: string;
  service: {
    name: string;
  }
  remarks: string;
 
}

export interface DisplayQueueItem {
  queueNumber: string;
  servicePointName: string;
  service: {
    name: string;
  };
}

export interface CreateDisplayRequest{
  name: string;
  code: string;
  mappedServicePointsGuidList:{

  }[]

}




//for kiosk 
export interface KioskCreate {
  guid: string;
  queueNumber: string;
  createTime: string;
  service: {
    name: string;
  }
}

export interface KioskService {
  guid: string;
  name: string; 
  numberOfWaitingQueues: number;
}

export interface KioskResponse {
  guid: string;
  name: string;
  mappedServices: KioskService[];
  code: string;
  isEKiosk: boolean;
  ipAddress: string;
  shouldVerifyViaIpAddress: boolean;
}

export interface KioskGetQueuePosition{
  queueNumber: string; 
  currentPosition: number;
  status: string;
  service: {
    name : string;
  }
  registeredAt: string; 
}


export interface SearchQueueRespond {
  guid: string;
  queueNumber: string;
  remarks: string;
  createTime: string;
  statusName: string;
  servicePointGuid: string ;
  servicePointName: string ;
  service: {
    guid: string;
    name: string;
  };
  currentPosition: number;
}

