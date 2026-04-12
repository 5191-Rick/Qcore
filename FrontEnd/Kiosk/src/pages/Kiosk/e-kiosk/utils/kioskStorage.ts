const KIOSK_GUID = 'ekiosk_guid';
const KIOSK_SECRET_KEY = 'ekiosk_secret';


export function saveKioskConfig(kioskGuid: string, secretKey: string): void {
  try {
    localStorage.setItem(KIOSK_GUID, kioskGuid);
    localStorage.setItem(KIOSK_SECRET_KEY, secretKey);
  } catch (error) {
    console.error('Failed to save kiosk config:', error);
    throw new Error('Unable to save kiosk configuration');
  }
}


export function getKioskGuid(): string | null {
  return localStorage.getItem(KIOSK_GUID);
}


export function getKioskSecretKey(): string | null {
  return localStorage.getItem(KIOSK_SECRET_KEY);
}

