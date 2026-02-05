import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { AuthService } from "./auth-service";
import { LoginRequest } from "./types";

export const AUTH_CONFIG_QUERY_KEY = "AUTH_CONFIG_QUERY_KEY";
export const CURRENT_USER_QUERY_KEY = "CURRENT_USER_QUERY_KEY";

/**
 * Hook para obtener la configuración de autenticación
 */
export function useAuthConfig(enabled: boolean = true) {
  return useQuery({
    queryKey: [AUTH_CONFIG_QUERY_KEY],
    queryFn: AuthService.getConfig,
    staleTime: 1000 * 60 * 5, // 5 minutos
    enabled,
  });
}

/**
 * Hook para obtener el usuario actual
 */
export function useCurrentUser(enabled: boolean = true) {
  return useQuery({
    queryKey: [CURRENT_USER_QUERY_KEY],
    queryFn: AuthService.getCurrentUser,
    staleTime: 1000 * 60 * 5, // 5 minutos
    enabled,
  });
}

/**
 * Hook para mutation de login
 */
export function useLoginMutation() {
  const queryClient = useQueryClient();
  
  return useMutation({
    mutationFn: (credentials: LoginRequest) => AuthService.login(credentials),
    onSuccess: () => {
      // Invalidar queries relacionadas después del login exitoso
      queryClient.invalidateQueries({ queryKey: [AUTH_CONFIG_QUERY_KEY] });
      queryClient.invalidateQueries({ queryKey: [CURRENT_USER_QUERY_KEY] });
    },
  });
}

/**
 * Hook para mutation de logout
 */
export function useLogoutMutation() {
  const queryClient = useQueryClient();
  
  return useMutation({
    mutationFn: () => AuthService.logout(),
    onSuccess: () => {
      // Limpiar todas las queries después del logout
      queryClient.clear();
    },
  });
}