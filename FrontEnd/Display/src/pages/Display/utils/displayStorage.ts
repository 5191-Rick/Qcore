// Storage key
const DISPLAY_JWT_TOKEN = 'display_jwt_token';

/**
 * Save JWT token to localStorage
 * @param jwtToken - The JWT token from API response
 */
export function saveDisplayConfig(jwtToken: string): void {
  try {
    localStorage.setItem(DISPLAY_JWT_TOKEN, jwtToken);
  } catch (error) {
    console.error('Failed to save JWT token:', error);
    throw new Error('Unable to save display configuration');
  }
}

/**
 * Get JWT token from localStorage
 * @returns JWT token or null if not found
 */
export function getJwtToken(): string | null {
  try {
    return localStorage.getItem(DISPLAY_JWT_TOKEN);
  } catch (error) {
    console.error('Failed to get JWT token:', error);
    return null;
  }
}

/**
 * Check if display is authenticated (has valid JWT token)
 * @returns true if JWT token exists, false otherwise
 */
export function isDisplayAuthenticated(): boolean {
  try {
    const token = localStorage.getItem(DISPLAY_JWT_TOKEN);
    return !!token;
  } catch (error) {
    console.error('Failed to check authentication:', error);
    return false;
  }
}

/**
 * Clear JWT token from localStorage
 */
export function clearDisplayConfig(): void {
  try {
    localStorage.removeItem(DISPLAY_JWT_TOKEN);
  } catch (error) {
    console.error('Failed to clear JWT token:', error);
    throw new Error('Unable to clear display configuration');
  }
}