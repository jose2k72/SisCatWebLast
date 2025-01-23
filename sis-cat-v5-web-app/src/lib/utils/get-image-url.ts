export function getImageUrl(imageName: string) {
    const basePath = import.meta.env.BASE_URL; // obtener el base path configurado en vite.config
    const imageUrl = new URL(`${basePath}${imageName}`, import.meta.url).href;
    console.log(basePath, imageUrl);
    return imageUrl;
}
