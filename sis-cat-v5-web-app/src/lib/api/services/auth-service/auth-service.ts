import request from "../../request";
import { AuthEndpoints } from "./config";
import { 
  LoginRequest, 
  LoginResponse, 
  UserConfig, 
  CurrentUserResponse, 
  LogoutResponse,
  AUTH_STORAGE_KEY,
  SisCatPermisos 
} from "./types";

/**
 * Service class for handling authentication-related API requests.
 */
export class AuthService {
  
  /**
   * Performs login with the provided credentials
   * 
   * @param credentials - User credentials (username/password)
   * @returns Promise with login response
   */
  public static readonly login = (credentials: LoginRequest): Promise<LoginResponse> => {
    return request({
      url: AuthEndpoints.login(),
      method: 'POST',
      data: credentials,
    });
  };

  /**
   * Gets the current user configuration from server
   * 
   * @returns Promise with user configuration
   */
  public static readonly getConfig = (): Promise<UserConfig> => {
    return request({
      url: AuthEndpoints.getConfig(),
      method: 'GET',
    });
  };

  /**
   * Gets current user information
   * 
   * @returns Promise with current user data
   */
  public static readonly getCurrentUser = (): Promise<CurrentUserResponse> => {
    return request({
      url: AuthEndpoints.getCurrentUser(),
      method: 'GET',
    });
  };

  /**
   * Performs logout of current user
   * 
   * @returns Promise with logout response
   */
  public static readonly logout = (): Promise<LogoutResponse> => {
    return request({
      url: AuthEndpoints.logout(),
      method: 'POST',
    });
  };

  // Static methods for localStorage management

  /**
   * Saves user data to localStorage
   * 
   * @param user - User data to save
   */
  public static saveUserToStorage(user: UserConfig): void {
    try {
      localStorage.setItem(AUTH_STORAGE_KEY, JSON.stringify(user));
    } catch (error) {
      console.error('Error saving user to localStorage:', error);
    }
  }

  /**
   * Gets user data from localStorage
   * 
   * @returns User data or null if not found
   */
  public static getUserFromStorage(): UserConfig | null {
    try {
      const userData = localStorage.getItem(AUTH_STORAGE_KEY);
      return userData ? JSON.parse(userData) : null;
    } catch (error) {
      console.error('Error getting user from localStorage:', error);
      return null;
    }
  }

  /**
   * Removes user data from localStorage
   */
  public static removeUserFromStorage(): void {
    try {
      localStorage.removeItem(AUTH_STORAGE_KEY);
    } catch (error) {
      console.error('Error removing user from localStorage:', error);
    }
  }

  /**
   * Checks if there's an authenticated user in localStorage
   * 
   * @returns true if user is authenticated, false otherwise
   */
  public static isAuthenticated(): boolean {
    const user = this.getUserFromStorage();
    return user?.isAuthenticated ?? false;
  }
}