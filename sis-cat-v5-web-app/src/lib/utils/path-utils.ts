/**
 * Returns the base path from the current window location's pathname.
 * It takes the first segment of the pathname and returns it as a string 
 * starting with a slash (e.g., "/siscat"). If no segment is found, an empty string is returned.
 *
 * @returns {string} The base path (e.g., "/siscat") or an empty string.
 */
export function getBasePath(): string {
  const parts = window.location.pathname.split('/');
  return parts[1] ? `/${parts[1]}` : '';
}

/**
 * Combines the window location's origin with the base path to provide the full application URL.
 * For example, if the origin is "http://localhost" and the base path is "/siscat", 
 * this function returns "http://localhost/siscat".
 *
 * @returns {string} The full application URL.
 */
export function getAppUrl(): string {
  return `${window.location.origin}${getBasePath()}`;
}

/**
 * Returns the backend API URL based on the environment.
 * In production, it uses the same base as the frontend app.
 * In development, it uses the local development server URL.
 *
 * @returns {string} The backend API base URL.
 */
export function getBackendUrl(): string {
  const backendBaseURL = import.meta.env.PROD ? getAppUrl() : 'https://localhost:5032';
  console.log('Backend Base URL:', backendBaseURL);
  return backendBaseURL;
}

/**
 * Constructs a full URL for an image asset based on the current application's base URL.
 * Assumes that image assets are located in an "assets" subdirectory at the app root.
 *
 * @param {string} imageName - The image file name (e.g., "home.jpg").
 * @returns {string} The complete URL to access the image (e.g., "http://localhost/siscat/assets/home.jpg").
 */
export function getImageUrl(imageName: string): string {
  const imageUrl = `${getAppUrl()}/${imageName}`;
  console.log('Base App URL:', getAppUrl(), 'Image URL:', imageUrl);
  return imageUrl;
}