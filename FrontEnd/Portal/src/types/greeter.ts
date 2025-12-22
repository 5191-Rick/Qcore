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
  service: Service;
  currentPosition: number;
}
