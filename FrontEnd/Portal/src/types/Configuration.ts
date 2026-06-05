import { UserModule } from "./Module";

export interface EditServicePointResponse {
  guid: string;
  name: string;
  mappedServicesList: {
    guid: string;
    priority: number;
  }[];
}


export interface CreateServiecPointResponse {
    name: string 
    mappedServicesList:{
        guid: string;
        priority: number;
    }[];
}



//service config 
export type DeleteResponse = boolean;

export interface ServiceResponse {
   guid: string;
   name: string;
   queuePrefix: string
   queueStartRange: string
   queueEndRange: string
   allowAppointments: boolean
}

//kiosk config 
export interface KioskResponse {
  guid: string;
  name: string;
  mappedServices: {
    guid: string;
    name: string;
  }[];
  mappedMedias: {
    guid: string;
    filename: string;
    filesize: number;
    uploadTimestampUTC:string;
    priority: number;
    mediaTypeId: number;
  }[];
  code: string;
  isEKiosk: boolean;
  ipAddress: string;
  shouldVerifyViaIpAddress: boolean;
}

export interface CreateKioskRequest {
  name: string;
  mappedServicesGuidList: string[];
  code: string;
  isEKiosk: boolean;
  ipAddress: string;
  shouldVerifyViaIpAddress: boolean;
}

export interface EditKioskRequest {
  guid: string;
  name: string;
  mappedServicesGuidList: string[];  
  code: string;
  isEKiosk: boolean;
  ipAddress: string;
  shouldVerifyViaIpAddress: boolean;
}


//for Display config 
export interface CreatEditDisplayRequest {
  guid?: string;
  name: string;
  mappedServicePointsGuidList: string[];
  code: string;
  marquee: string;
}

export interface DisplayResponse {
  guid: string;
  name: string;
  mappedServicePoints: {
    guid: string;
    name: string;
    mappedServices: {
      guid: string;
      name: string;
      priority: number;
    }[];
  }[];
  mappedMedias: {
    guid: string;
    filename: string;
    filesize: number;
    uploadTimestampUTC:string;
    priority: number;
    mediaTypeId: number;
  }[];
  marquee: string ;
  code: string ;
}

//For User config 
export interface CreateUserRequest{
  userName: string;
  displayName: string;
  password: string;
  isSuperAdmin: boolean;
  mappedModulesIdList: number[];
}

export interface UserDto {
  guid: string;
  username: string;
  displayName: string;
  isSuperAdmin: boolean;
  mappedModulesList: UserModule[];
}

export interface EditUserRequest {
  guid: string;
  userName: string;
  displayName: string;
  isSuperAdmin: boolean;
  mappedModulesIdList: number[];
}
