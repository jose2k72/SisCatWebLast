/**
 * A collection of endpoint functions for the Auth service.
 * Each function returns the corresponding API endpoint URL as a string.
 */
export const AuthEndpoints = {
  login: () => "/Auth/login",
  logout: () => "/Auth/logout", 
  getConfig: () => "/Auth/config",
  getCurrentUser: () => "/Auth/current-user",
};