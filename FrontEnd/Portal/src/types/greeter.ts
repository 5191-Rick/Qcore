export interface Service {
  serviceGuid: string;
  remarks: string;
}

export interface GreeterQueueResponse {
  guid: string;
  queueNumber: string;
  remarks: string;
  createTime: string;
  servingTime: string;
  endTime: string;
  statusId: number;
  statusName: string;
  servicePointGuid: string;
  servicePointName: string;
  service:{
    guid: string;
    name: string;
  }
  currentPosition: number;
  
}

export interface EditRemarksRequest {
  queueGuid: string;
  remarks: string;
}

export interface QueueStatuses{
  id: number;
  name: string;
  description: string | undefined;
  queueStatusTypeId: number;
  isDeleted: boolean;
}