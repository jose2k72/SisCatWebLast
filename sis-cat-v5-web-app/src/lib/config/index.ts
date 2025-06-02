import { AppConfig } from "@/lib/types/config";
import { useQuery } from "@tanstack/react-query";
import { getAppUrl } from "../utils/path-utils";

let cachedConfig: AppConfig;

export const loadConfig = async (): Promise<AppConfig> => {
    if (cachedConfig) return cachedConfig; // Usa la versión almacenada en memoria

    const response = await fetch(`${getAppUrl()}/config.json`);

    if (!response.ok) throw new Error(`Error al cargar configuración: ${response.statusText}`);

    const config = await response.json();

    if (!config.MAP_URL || typeof config.MAP_URL !== "string") {
        throw new Error("Falta o es incorrecto MAP_URL");
    }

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

