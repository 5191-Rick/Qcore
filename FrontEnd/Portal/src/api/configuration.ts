import { axiosInstanceDisplay, axiosInstanceKiosk, axiosInstanceService, axiosInstanceServicePoint, axiosInstanceUser} from './axiosInstance';

import { EditServicePointResponse, CreateServiecPointResponse, DeleteResponse, ServiceResponse,
    KioskResponse, CreateKioskRequest, EditKioskRequest, CreatEditDisplayRequest,DisplayResponse, CreateUserRequest,
    UserDto,
    EditUserRequest
} from '../types/Configuration';
import { UserModule } from '../types/Module';
import { ServicePoint, TypeofServices } from '../types/Queue';


export async function EditServicePointApi(
  guid: string,
  name: string,
  mappedServicesList: { guid: string; priority: number }[]): Promise<EditServicePointResponse> {
    const body={
    guid,
    name,
    mappedServicesList
  };
  const response = await axiosInstanceServicePoint.put<EditServicePointResponse>('/Edit',body);
  return response.data;
  }

export async function createServicePointApi(
    name: string,
    mappedServicesList:{guid: string; priority:number} []): Promise<CreateServiecPointResponse> {
        const body={
            name,
            mappedServicesList
        };
    const response= await axiosInstanceServicePoint.post<CreateServiecPointResponse>('/Create',body);
    return response.data;
    }


export async function DeleteServicePointApi(guid: string): Promise<DeleteResponse> {
  const response = await axiosInstanceServicePoint.delete<DeleteResponse>(`/Delete/${guid}`);
  return response.data; 
}

export async function fetchServicePointListApi(): Promise<ServicePoint[]> {
  const response = await axiosInstanceServicePoint.get<ServicePoint[]>('/GetList');
  return response.data;
}


//For sevice config 
export async function DeleteServiceApi(guid: string): Promise<DeleteResponse> {
  const response = await axiosInstanceService.delete<DeleteResponse>(`/Delete/${guid}`);
  return response.data; 
}

export async function EditServiceApi(
    guid:string,
    name:string,
    queuePrefix: string,
    queueStartRange: string,
    queueEndRange: string,
    allowAppointments: boolean

): Promise<ServiceResponse> {
    const body={
        guid,
        name,
        queuePrefix,
        queueStartRange,
        queueEndRange,
        allowAppointments
    };
    const response = await axiosInstanceService.put<ServiceResponse>('/Edit', body);
    return response.data;
}

export async function createServiceApi(
    name: string,
    queuePrefix: string,
    queueStartRange: string,
    queueEndRange: string,
    allowAppointments: boolean
): Promise<ServiceResponse> {
    const body={
        name,
        queuePrefix,
        queueStartRange,
        queueEndRange,
        allowAppointments
    };
    const response= await axiosInstanceService.post<ServiceResponse>('/Create',body);
    return response.data;
    }

export async function fetchServiceListApi(): Promise<TypeofServices[]> {
  const response = await axiosInstanceService.get<TypeofServices[]>('/GetList');
  return response.data;  
}


//For kiosk config 
export async function deleteKioskApi(guid: string): Promise<DeleteResponse> {
  const response = await axiosInstanceKiosk.delete<DeleteResponse>(`/Delete/${guid}`);
  return response.data; 
}

export async function createKioskApi(request: CreateKioskRequest): Promise<KioskResponse> {
    const response = await axiosInstanceKiosk.post<KioskResponse>('/Create', request);
    return response.data;
}

export async function editKioskApi (request: EditKioskRequest): Promise<KioskResponse>{
    const response= await axiosInstanceKiosk.put<KioskResponse>('/Edit',request);
    return response.data;
}
export async function fetchKioskListApi(): Promise<KioskResponse[]> {
  const response = await axiosInstanceKiosk.get<KioskResponse[]>('/GetList');
  return response.data;
}


//For display config 
export async function deleteDisplayApi(guid: string): Promise<DeleteResponse> {
  const response = await axiosInstanceDisplay.delete<DeleteResponse>(`/Delete/${guid}`);
  return response.data; 
}

export async function createDisplayApi(request: CreatEditDisplayRequest): Promise<DisplayResponse> {
  const response = await axiosInstanceDisplay.post<DisplayResponse>('/Create', request);
  return response.data;
}

export async function editDisplayApi(request: CreatEditDisplayRequest): Promise<DisplayResponse> {
  const response = await axiosInstanceDisplay.put<DisplayResponse>('/Edit', request);
  return response.data;
}

export async function fetchDisplayListApi(): Promise<DisplayResponse[]> {
  const response = await axiosInstanceDisplay.get<DisplayResponse[]>('/GetList');
  return response.data;
}

//for user config 
export async function createUserApi(request: CreateUserRequest): Promise<void>{
    await axiosInstanceUser.post('/create',request)
}
export async function fetchUserListApi(): Promise<UserDto[]> {
  const response = await axiosInstanceUser.get<UserDto[]>('/GetList');
  return response.data;
}

export async function fetchAvailableModulesListApi(): Promise<UserModule[]> {
  const response = await axiosInstanceUser.get<UserModule[]>('/GetAvailableUserModuleList');
  return response.data;
}

export async function deleteUserApi(guid: string): Promise<DeleteResponse> {
  const response = await axiosInstanceUser.delete<DeleteResponse>(`/Delete/${guid}`);
  return response.data; 
}

export async function editUserApi(request: EditUserRequest): Promise<UserDto> {
  const response = await axiosInstanceUser.put<UserDto>('/Edit', request);
  return response.data;
}

export async function changePasswordApi(guid: string, newPassword: string): Promise<void> {
 await axiosInstanceUser.put(
    '/AdminChangePassword',
    {
      guid: guid,
      newPassword: newPassword,
    }, 
  );
}

//for media mapping
export async function assignVideoDisplay(displayGuid: string, videoGuid: string): Promise<void>{
  await axiosInstanceDisplay.put(
    '/AssignVideo',
    {
      videoGuid: videoGuid,
      displayGuid: displayGuid,
    }
  )
}

export async function assignImagesDisplay(displayGuid: string, imageGuids: string[]): Promise<void> {
  await axiosInstanceDisplay.put(
    '/AssignImages',
    {
      imageGuids: imageGuids,
      displayGuid: displayGuid,
    }
  );
}

export async function assignVideoKiosk(kioskGuid: string, videoGuid: string): Promise<void>{
  await axiosInstanceKiosk.put(
    '/AssignVideo',
    {
      videoGuid: videoGuid,
      kioskGuid: kioskGuid,
    }
  )
}

export async function assignImagesKiosk(kioskGuid: string, imageGuids: string[]): Promise<void> {
  await axiosInstanceKiosk.put(
    '/AssignImages',
    {
      imageGuids: imageGuids,
      kioskGuid: kioskGuid,    
    }
  );
}

export async function clearKioskMedia(guid: string): Promise<DeleteResponse> {
  const response = await axiosInstanceKiosk.delete<DeleteResponse>(`/ClearMedia/${guid}`);
  return response.data; 
}

export async function clearDisplayMedia(guid: string): Promise<DeleteResponse> {
  const response = await axiosInstanceDisplay.delete<DeleteResponse>(`/ClearMedia/${guid}`);
  return response.data; 
}
