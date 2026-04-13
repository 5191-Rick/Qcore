export const enum ReportType {
    WaitingTime = 1,
    ServingTime = 2,
};

export interface QueueReportByServiceReportFilter {
  startDate: Date;
  endDate: Date;
  serviceList: string[];
}

export interface QueueReportByServiceReport {
  list: QueueReportByServiceReportInnerValue[];

  reportType: ReportType;
  startDate: Date;
  endDate: Date;
  filteredServices: string;

  lessThanTenMinsPercent: Number; 
  tenToTwentyMinsPercent: Number; 
  twentyToThirtyMinsPercent: Number;
  thirtyToFortyMinsPercent: Number;
  fortyToFiftyMinsPercent: Number;
  fiftyToSixtyMinsPercent: Number;
  moreThanSixtyMinsPercent: Number;
  lessThanTenMinsTotalCount: Number;
  tenToTwentyMinsTotalCount: Number;
  twentyToThirtyMinsTotalCount: Number;
  thirtyToFortyMinsTotalCount: Number;
  fortyToFiftyMinsTotalCount: Number;
  fiftyToSixtyMinsTotalCount: Number;
  moreThanSixtyMinsTotalCount: Number;
  totalCount: Number;
}

export interface QueueReportByServiceReportInnerValue {
  serviceName: string;
  lessThanTenMinsCount: Number;
  tenToTwentyMinsCount: Number;
  twentyToThirtyMinsCount: Number;
  thirtyToFortyMinsCount: Number;
  fortyToFiftyMinsCount: Number;
  fiftyToSixtyMinsCount: Number;
  moreThanSixtyMinsCount: Number;
  count: Number;
  minTime: Number;
  avgTime: Number;
  maxTime: Number;
}



export interface QueueReportByServicePointReportFilter {
  startDate: Date;
  endDate: Date;
  servicePointList: string[];
}

export interface QueueReportByServicePointReport {
  list: QueueReportByServicePointReportInnerValue[];

  reportType: ReportType;
  startDate: Date;
  endDate: Date;
  filteredServicePoints: string;

  lessThanTenMinsPercent: Number; 
  tenToTwentyMinsPercent: Number; 
  twentyToThirtyMinsPercent: Number;
  thirtyToFortyMinsPercent: Number;
  fortyToFiftyMinsPercent: Number;
  fiftyToSixtyMinsPercent: Number;
  moreThanSixtyMinsPercent: Number;
  lessThanTenMinsTotalCount: Number;
  tenToTwentyMinsTotalCount: Number;
  twentyToThirtyMinsTotalCount: Number;
  thirtyToFortyMinsTotalCount: Number;
  fortyToFiftyMinsTotalCount: Number;
  fiftyToSixtyMinsTotalCount: Number;
  moreThanSixtyMinsTotalCount: Number;
  totalCount: Number;
}

export interface QueueReportByServicePointReportInnerValue {
  servicePointName: string;
  lessThanTenMinsCount: Number;
  tenToTwentyMinsCount: Number;
  twentyToThirtyMinsCount: Number;
  thirtyToFortyMinsCount: Number;
  fortyToFiftyMinsCount: Number;
  fiftyToSixtyMinsCount: Number;
  moreThanSixtyMinsCount: Number;
  count: Number;
  minTime: Number;
  avgTime: Number;
  maxTime: Number;
}


export interface QueueReportByUserReportFilter {
  startDate: Date;
  endDate: Date;
  userList: string[];
}

export interface QueueReportByUserReport {
  list: QueueReportByUserReportInnerValue[];

  reportType: ReportType;
  startDate: Date;
  endDate: Date;
  filteredUsers: string;

  lessThanTenMinsPercent: Number; 
  tenToTwentyMinsPercent: Number; 
  twentyToThirtyMinsPercent: Number;
  thirtyToFortyMinsPercent: Number;
  fortyToFiftyMinsPercent: Number;
  fiftyToSixtyMinsPercent: Number;
  moreThanSixtyMinsPercent: Number;
  lessThanTenMinsTotalCount: Number;
  tenToTwentyMinsTotalCount: Number;
  twentyToThirtyMinsTotalCount: Number;
  thirtyToFortyMinsTotalCount: Number;
  fortyToFiftyMinsTotalCount: Number;
  fiftyToSixtyMinsTotalCount: Number;
  moreThanSixtyMinsTotalCount: Number;
  totalCount: Number;
}

export interface QueueReportByUserReportInnerValue {
  userName: string;
  lessThanTenMinsCount: Number;
  tenToTwentyMinsCount: Number;
  twentyToThirtyMinsCount: Number;
  thirtyToFortyMinsCount: Number;
  fortyToFiftyMinsCount: Number;
  fiftyToSixtyMinsCount: Number;
  moreThanSixtyMinsCount: Number;
  count: Number;
  minTime: Number;
  avgTime: Number;
  maxTime: Number;
}


export interface QueueReportByDateReportFilter {
  startDate: Date;
  endDate: Date;
}

export interface QueueReportByDateReport {
  list: QueueReportByDateReportInnerValue[];

  reportType: ReportType;
  startDate: Date;
  endDate: Date;
  filteredServicePoints: string;

  lessThanTenMinsPercent: Number; 
  tenToTwentyMinsPercent: Number; 
  twentyToThirtyMinsPercent: Number;
  thirtyToFortyMinsPercent: Number;
  fortyToFiftyMinsPercent: Number;
  fiftyToSixtyMinsPercent: Number;
  moreThanSixtyMinsPercent: Number;
  lessThanTenMinsTotalCount: Number;
  tenToTwentyMinsTotalCount: Number;
  twentyToThirtyMinsTotalCount: Number;
  thirtyToFortyMinsTotalCount: Number;
  fortyToFiftyMinsTotalCount: Number;
  fiftyToSixtyMinsTotalCount: Number;
  moreThanSixtyMinsTotalCount: Number;
  totalCount: Number;
}

export interface QueueReportByDateReportInnerValue {
  date: Date;
  lessThanTenMinsCount: Number;
  tenToTwentyMinsCount: Number;
  twentyToThirtyMinsCount: Number;
  thirtyToFortyMinsCount: Number;
  fortyToFiftyMinsCount: Number;
  fiftyToSixtyMinsCount: Number;
  moreThanSixtyMinsCount: Number;
  count: Number;
  minTime: Number;
  avgTime: Number;
  maxTime: Number;
}


export interface QueueAuditReportFilter {
  startDate: Date;
  endDate: Date;
}

export interface QueueAuditReportData {
  list: QueueAuditReportQueue[];

  startDate: Date;
  endDate: Date;
}

export interface QueueAuditReportQueue {
  journeys: QueueAuditReportQueueJourney[];

  queueNumber: string;
  remarks: string;
}

export interface QueueAuditReportQueueJourney {
  action: string;
  timestamp: Date;
  status: string;
  service: string;
  user: string;
  servicePoint: string;
}

//appointment report module
export interface AppointmentReportInput {
  startDate: Date;
  endDate: Date;
  serviceList: string[];
  contactFilter: string;
}

export interface AppointmentReportDto {
  list: AppointmentReportItem[];
  startDate: Date;
  endDate: Date;
}

export interface AppointmentReportItem {
  contact: string;
  serviceName: string;
  createdTimestamp: Date;
  timeslot: Date;
  isCheckedIn: boolean;
  checkInTimestamp?: Date;
  isCanceled: boolean;
  canceledTimestamp?: Date;
  queueNumber: string;
}

