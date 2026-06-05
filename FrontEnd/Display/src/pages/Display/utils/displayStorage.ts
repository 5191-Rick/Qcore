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

export function getGuidFromToken(): string | null {
  try {
    const token = getJwtToken();

    if (!token) {
      console.error("JWT token not found");
      return null;
    }

    const parsed = parseJwt(token);

    if (!parsed?.DisplayGuid) {
      console.error("DisplayGuid not found in token");
      return null;
    }

    return parsed.DisplayGuid;
  } catch (error) {
    console.error("Failed to parse JWT token:", error);
    return null;
  }
}

function parseJwt (token: string) {
    const base64Url = token.split('.')[1];
    const base64 = base64Url.replace(/-/g, '+').replace(/_/g, '/');
    const jsonPayload = decodeURIComponent(window.atob(base64).split('').map(function(c) {
        return '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2);
    }).join(''));

    return JSON.parse(jsonPayload);
}