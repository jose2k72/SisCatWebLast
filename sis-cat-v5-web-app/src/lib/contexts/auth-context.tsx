import React, { createContext, useContext, useEffect, useState, ReactNode } from 'react';
import { toast } from 'react-toastify';
import { AuthService } from '@/lib/api/services/auth-service';
import { 
  AuthContextType, 
  UserConfig, 
  LoginRequest,
  SisCatPermisos 
} from '@/lib/api/services/auth-service';

// Crear el contexto
const AuthContext = createContext<AuthContextType | undefined>(undefined);

interface AuthProviderProps {
  children: ReactNode;
}

/**
 * Provider del contexto de autenticación
 * Maneja el estado global de autenticación y proporciona métodos para login/logout
 */
export function AuthProvider({ children }: AuthProviderProps) {
  const [user, setUser] = useState<UserConfig | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  // Verificar si hay usuario en localStorage al cargar la app
  useEffect(() => {
    const checkAuthStatus = () => {
      try {
        const storedUser = AuthService.getUserFromStorage();
        if (storedUser && storedUser.isAuthenticated) {
          setUser(storedUser);
        }
      } catch (error) {
        console.error('Error verificando estado de autenticación:', error);
        AuthService.removeUserFromStorage();
      } finally {
        setIsLoading(false);
      }
    };

    checkAuthStatus();
  }, []);

  /**
   * Función de login
   * @param credentials - Credenciales de usuario
   * @returns true si el login fue exitoso, false en caso contrario
   */
  const login = async (credentials: LoginRequest): Promise<boolean> => {
    setIsLoading(true);
    try {
      const response = await AuthService.login(credentials);
      
      if (response.success && response.isAuthenticated) {
        const userConfig: UserConfig = {
          userName: response.userName!,
          userPermissions: response.userPermissions! as SisCatPermisos,
          isAuthenticated: response.isAuthenticated,
          annoFiscal: response.annoFiscal!,
          dbVersion: response.dbVersion,
          webVersion: response.webVersion,
        };

        // Guardar en estado y localStorage
        setUser(userConfig);
        AuthService.saveUserToStorage(userConfig);
        
        toast.success(`¡Bienvenido, ${userConfig.userName}!`);
        return true;
      } else {
        toast.error(response.message || 'Error en las credenciales');
        return false;
      }
    } catch (error: any) {
      console.error('Error en login:', error);
      toast.error('Error de conexión. Intente nuevamente.');
      return false;
    } finally {
      setIsLoading(false);
    }
  };

  /**
   * Función de logout
   */
  const logout = async (): Promise<void> => {
    setIsLoading(true);
    try {
      // Llamar al endpoint de logout
      await AuthService.logout();
      toast.success('Sesión cerrada correctamente');
    } catch (error) {
      console.error('Error en logout:', error);
      // Continuar con el logout local aunque falle el servidor
      toast.warning('Error al cerrar sesión en el servidor, pero se cerró localmente');
    } finally {
      // Limpiar estado local y localStorage
      setUser(null);
      AuthService.removeUserFromStorage();
      setIsLoading(false);
    }
  };

  /**
   * Función para refrescar los datos del usuario
   */
  const refreshUser = async (): Promise<void> => {
    if (!user) return;

    try {
      const currentUser = await AuthService.getCurrentUser();
      const updatedUser: UserConfig = {
        userName: currentUser.UserName,
        userPermissions: currentUser.Permissions as SisCatPermisos,
        isAuthenticated: currentUser.IsAuthenticated,
        annoFiscal: currentUser.AnnoFiscal,
        dbVersion: user.dbVersion, // Mantener los valores existentes
        webVersion: user.webVersion,
      };

      setUser(updatedUser);
      AuthService.saveUserToStorage(updatedUser);
    } catch (error) {
      console.error('Error refrescando usuario:', error);
      // Si falla, mantener el usuario actual pero mostrar advertencia
      toast.warning('No se pudo actualizar la información del usuario');
    }
  };

  const contextValue: AuthContextType = {
    user,
    login,
    logout,
    isLoading,
    isAuthenticated: user?.isAuthenticated ?? false,
    refreshUser,
  };

  return (
    <AuthContext.Provider value={contextValue}>
      {children}
    </AuthContext.Provider>
  );
}

/**
 * Hook para usar el contexto de autenticación
 * @returns El contexto de autenticación
 * @throws Error si se usa fuera del AuthProvider
 */
export function useAuth(): AuthContextType {
  const context = useContext(AuthContext);
  
  if (context === undefined) {
    throw new Error('useAuth debe ser usado dentro de un AuthProvider');
  }
  
  return context;
}

export default AuthContext;