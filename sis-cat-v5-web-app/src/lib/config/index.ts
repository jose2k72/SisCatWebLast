import { AppConfig } from "@/lib/types/config";
import { useQuery } from "@tanstack/react-query";
import { getAppUrl } from "../utils/path-utils";

let cachedConfig: AppConfig;

export const loadConfig = async (): Promise<AppConfig> => {
    if (cachedConfig) return cachedConfig; // Usa la versión almacenada en memoria

    // Determinar qué archivo de configuración usar basado en el entorno
    const isDevelopment = import.meta.env.DEV;
    const configFile = isDevelopment ? 'config.development.json' : 'config.json';
    
    console.log(`🔧 Cargando configuración desde: ${configFile} (isDev: ${isDevelopment})`);
    
    const response = await fetch(`${getAppUrl()}/${configFile}`);

    if (!response.ok) {
        // Si falla el archivo de desarrollo, intentar con el de producción
        if (isDevelopment) {
            console.warn(`❌ No se pudo cargar ${configFile}, intentando con config.json`);
            const fallbackResponse = await fetch(`${getAppUrl()}/config.json`);
            if (!fallbackResponse.ok) {
                throw new Error(`Error al cargar configuración: ${fallbackResponse.statusText}`);
            }
            const config = await fallbackResponse.json();
            cachedConfig = config;
            return cachedConfig;
        }
        throw new Error(`Error al cargar configuración: ${response.statusText}`);
    }

    const config = await response.json();

    if (!config.MAP_URL || typeof config.MAP_URL !== "string") {
        throw new Error("Falta o es incorrecto MAP_URL");
    }
    
    if (!config.API_BASE_URL || typeof config.API_BASE_URL !== "string") {
        throw new Error("Falta o es incorrecto API_BASE_URL");
    }

    console.log(`✅ Configuración cargada exitosamente. MAP_URL: ${config.MAP_URL}`);
    
    cachedConfig = config;
    return cachedConfig;
};

export const useConfig = () => {
    return useQuery<AppConfig>({
        queryKey: ["config"],
        queryFn: loadConfig,
        staleTime: Infinity,
    });
};

