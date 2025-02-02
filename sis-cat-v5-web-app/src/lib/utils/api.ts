/**
 * Retrieves the base path from the current window location's pathname.
 * The base path is determined by the first segment of the pathname.
 * 
 * @returns The base path of the current site, or an empty string if no base path is found.
 */
export function getBasePath() {
    // Obtener la primera parte del pathname que indica el nombre del sitio
    const basePath = window.location.pathname.split('/')[1] ? `/${window.location.pathname.split('/')[1]}` : '';
    console.log('basePath', basePath)
    return basePath;
  }
  