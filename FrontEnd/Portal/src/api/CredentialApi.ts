import {axiosInstanceAuth, axiosInstanceUser} from './axiosInstance';


export async function loginApi(username: string, password: string): Promise<void> {
  await axiosInstanceAuth.post(
    '/login',
    {
      userName: username,
      password: password,
    },
   
  );
}

export async function logoutApi(): Promise<void> {
  await axiosInstanceAuth.post(
    '/logout',
    {},
   
  );
}

export async function changePasswordApi( oldPassword: string, newPassword: string): Promise<void> {
  await axiosInstanceUser.put(
    '/ChangePassword',
    {
      oldPassword: oldPassword,
      newPassword: newPassword,
    }, 
  );
}

