import { getAppUrl } from './path-utils';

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
