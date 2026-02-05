// Tipos para autenticación basados en el controlador AuthController

export interface LoginRequest {
  username: string;
  password: string;
}

export interface LoginResponse {
  success: boolean;
  userName?: string;
  userPermissions?: number;
  isAuthenticated?: boolean;
  annoFiscal?: number;
  dbVersion?: string;
  webVersion?: string;
  message?: string;
}

export interface UserConfig {
  userName: string;
  userPermissions: SisCatPermisos;
  isAuthenticated: boolean;
  annoFiscal: number;
  dbVersion?: string;
  webVersion?: string;
}

export interface CurrentUserResponse {
  UserName: string;
  Permissions: number;
  IsAuthenticated: boolean;
  AnnoFiscal: number;
}

export interface LogoutResponse {
  Success: boolean;
  Message: string;
}

export interface AuthContextType {
  user: UserConfig | null;
  login: (credentials: LoginRequest) => Promise<boolean>;
  logout: () => Promise<void>;
  isLoading: boolean;
  isAuthenticated: boolean;
  refreshUser: () => Promise<void>;
}

// Enum para los permisos de usuario según el backend real
export enum SisCatPermisos {
  None = 0,
  Admin = 1,
  Baja = 2,
  Alta = 4,
  BajaManzana = 8,
  Modificar = 16,
  Reportes = 32,
  CalculoIBI = 64,
  ControlProduccion = 128,
  Cartografia = 256,
  CasosEspeciales = 512,
  PermisosExtras = 1024,
  ForzarRecalculoTotal = 2048,
  IniciarTramites = 4096,        // DEPRECATED
  FinalizarTramites = 8192,       // DEPRECATED
  PrintNotificacionEnTramite = 16384,
  ConsultaAlfanumerica = 32768,
  ManejoHistoricos = 65536,
  Recaudacion = 131072,
  Indemnizaciones = 262144,
  CACEdicionLimitada = 524288,
  CACNoNotifica2023 = 1048576,
  ArriendosFicha4 = 2097152,      // DEPRECATED
  ArriendosFicha5 = 4194304,      // DEPRECATED
  EditarCamposAlteranIBI = 8388608,
  EditarCamposAlteranIBI_Nivel2 = 16777216,
  VerAccesoRestringido = 33554432,
  Replicar = 67108864,
  CambiarTipoValoracion = 134217728,
  GestionarTramites = 268435456,   // DEPRECATED
  GestionarAlertas = 536870912,    // DEPRECATED
  SetCompatibilidadINETER = 1073741824
}

// Constantes para localStorage
export const AUTH_STORAGE_KEY = 'siscat_auth_user';

// Helper function para obtener el nombre del permiso
export function getPermissionName(permission: SisCatPermisos): string {
  switch (permission) {
    case SisCatPermisos.Admin:
      return 'Administrador';
    case SisCatPermisos.Baja:
      return 'Baja';
    case SisCatPermisos.Alta:
      return 'Alta';
    case SisCatPermisos.BajaManzana:
      return 'Baja Manzana';
    case SisCatPermisos.Modificar:
      return 'Modificar';
    case SisCatPermisos.Reportes:
      return 'Reportes';
    case SisCatPermisos.CalculoIBI:
      return 'Cálculo IBI';
    case SisCatPermisos.ControlProduccion:
      return 'Control Producción';
    case SisCatPermisos.Cartografia:
      return 'Cartografía';
    case SisCatPermisos.CasosEspeciales:
      return 'Casos Especiales';
    default:
      return 'Usuario';
  }
}

/**
 * Verifica si el usuario tiene un permiso específico
 * IMPORTANTE: Los administradores (Admin) tienen TODOS los permisos automáticamente
 * 
 * @param userPermissions - Permisos del usuario actual
 * @param requiredPermission - Permiso requerido a verificar
 * @returns true si tiene el permiso o es Admin, false en caso contrario
 */
export function hasPermission(userPermissions: SisCatPermisos, requiredPermission: SisCatPermisos): boolean {
  // Los administradores tienen TODOS los permisos automáticamente
  if ((userPermissions & SisCatPermisos.Admin) === SisCatPermisos.Admin) {
    return true;
  }
  
  // Para usuarios no admin, verificar el permiso específico usando bitwise
  return (userPermissions & requiredPermission) === requiredPermission;
}

/**
 * Verifica si el usuario es administrador
 * 
 * @param userPermissions - Permisos del usuario actual
 * @returns true si es administrador, false en caso contrario
 */
export function isAdmin(userPermissions: SisCatPermisos): boolean {
  return (userPermissions & SisCatPermisos.Admin) === SisCatPermisos.Admin;
}

/**
 * Verifica si el usuario tiene TODOS los permisos especificados
 * Los administradores automáticamente cumplen esta condición
 * 
 * @param userPermissions - Permisos del usuario actual
 * @param requiredPermissions - Array de permisos requeridos
 * @returns true si tiene todos los permisos o es Admin, false en caso contrario
 */
export function hasAllPermissions(userPermissions: SisCatPermisos, requiredPermissions: SisCatPermisos[]): boolean {
  // Los administradores tienen todos los permisos
  if (isAdmin(userPermissions)) {
    return true;
  }
  
  // Verificar que tenga todos los permisos especificados
  return requiredPermissions.every(permission => hasPermission(userPermissions, permission));
}

/**
 * Verifica si el usuario tiene AL MENOS UNO de los permisos especificados
 * Los administradores automáticamente cumplen esta condición
 * 
 * @param userPermissions - Permisos del usuario actual
 * @param requiredPermissions - Array de permisos donde al menos uno es requerido
 * @returns true si tiene al menos uno de los permisos o es Admin, false en caso contrario
 */
export function hasAnyPermission(userPermissions: SisCatPermisos, requiredPermissions: SisCatPermisos[]): boolean {
  // Los administradores tienen todos los permisos
  if (isAdmin(userPermissions)) {
    return true;
  }
  
  // Verificar que tenga al menos uno de los permisos especificados
  return requiredPermissions.some(permission => hasPermission(userPermissions, permission));
}