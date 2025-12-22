

export interface UseTOTPResult {
  totp: string;
  remainingSeconds: number;
  isGenerating: boolean;
  regenerateTOTP: () => Promise<void>;
}       

export interface UseTOTPWithSecretResult {
  totp: string;
  remainingSeconds: number;
  isGenerating: boolean;
  setKioskCode: (code: string) => void;
  clearSecret: () => void;
}

export interface EKioskSecretKey{
  kioskGuid: string;
  secretKey: string;
}

export interface EkioskJwtToken{
  Totp: string;
}


export interface EKioskService{
  guid: string;
  name: string; 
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
