# SisCat V5 - Web Application

Aplicación web del Sistema de Catastro versión 5, desarrollada con React, TypeScript, Vite y Material UI.

## 🚀 Tecnologías Principales

- **React 18** - Librería de interfaz de usuario
- **TypeScript** - Tipado estático para JavaScript
- **Vite** - Herramienta de construcción y desarrollo rápido
- **Material UI (MUI)** - Componentes de interfaz de usuario
- **TanStack Router** - Routing avanzado para React
- **TanStack Query** - Manejo de estado del servidor
- **Axios** - Cliente HTTP para comunicación con la API

## 📁 Estructura del Proyecto

```
src/
├── components/          # Componentes reutilizables
├── lib/
│   ├── api/            # Configuración y servicios de API
│   │   └── services/   # Servicios específicos (auth, etc.)
│   ├── contexts/       # Contextos de React
│   ├── hooks/          # Hooks personalizados
│   ├── types/          # Definiciones de tipos TypeScript
│   ├── utils/          # Utilidades generales
│   └── theme/          # Configuración del tema MUI
├── routes/             # Páginas y rutas de la aplicación
│   └── _privates/      # Rutas protegidas por autenticación
└── assets/             # Recursos estáticos
```

## 🔐 Sistema de Autenticación

La aplicación implementa un sistema de autenticación completo que se comunica con la API del backend:

### Credenciales de Acceso
- **Usuario:** `admin`
- **Contraseña:** `admin`

### Funcionalidades de Autenticación

#### 1. **Login**
- Formulario de inicio de sesión en la ruta raíz (`/`)
- Validación de credenciales contra la API (`POST /Auth/login`)
- Almacenamiento seguro en localStorage
- Redirección automática a rutas protegidas tras login exitoso

#### 2. **Protección de Rutas**
- Todas las rutas bajo `/_privates/` están protegidas
- Verificación automática de autenticación antes de cargar rutas
- Redirección al login si no hay sesión válida
- Validación tanto en cliente (localStorage) como en servidor

#### 3. **Gestión de Sesión**
- Persistencia de sesión en localStorage
- Verificación automática al cargar la aplicación
- Actualización de información del usuario
- Manejo de tokens y configuración del usuario

#### 4. **Logout**
- Botón de cierre de sesión en la barra de navegación
- Limpieza completa de datos locales
- Llamada al endpoint de logout (`POST /Auth/logout`)
- Redirección automática al login

### Datos del Usuario

El sistema almacena la siguiente información del usuario autenticado:

```typescript
interface UserConfig {
  userName: string;                    // Nombre del usuario
  userPermissions: SisCatPermisos;    // Permisos usando enum bitwise (Admin = 1)
  isAuthenticated: boolean;           // Estado de autenticación
  annoFiscal: number;                // Año fiscal actual
  dbVersion?: string;                // Versión de la base de datos
  webVersion?: string;               // Versión de la aplicación web
}
```

### ⚠️ **IMPORTANTE: Permisos de Administrador**

**Los administradores (Admin) tienen TODOS los permisos automáticamente**, sin importar qué otros permisos específicos tengan configurados. Esto significa:

- ✅ `hasPermission(userPermissions, cualquierPermiso)` → `true` si es Admin
- ✅ `hasAllPermissions(userPermissions, [array])` → `true` si es Admin  
- ✅ `hasAnyPermission(userPermissions, [array])` → `true` si es Admin

```typescript
// Ejemplo: Admin siempre puede todo
const esAdmin = isAdmin(user.userPermissions);
const puedeVerReportes = hasPermission(user.userPermissions, SisCatPermisos.Reportes);
// Si esAdmin = true, entonces puedeVerReportes = true automáticamente
```

### Estructura de Archivos de Autenticación

```
src/lib/
├── types/auth.ts              # Tipos TypeScript para autenticación
├── api/services/auth-service.ts # Servicio de comunicación con API
├── contexts/auth-context.tsx   # Contexto global de autenticación
└── hooks/use-auth-utils.ts    # Utilidades para manejo de auth
```

### Uso en Componentes

```tsx
import { useAuth } from '@/lib/contexts/auth-context';
import { useAuthUtils } from '@/lib/hooks/use-auth-utils';
import { SisCatPermisos } from '@/lib/api/services/auth-service';

function MiComponente() {
  const { user, logout, isAuthenticated } = useAuth();
  const { 
    isAdmin, 
    hasSpecificPermission, 
    hasAnyPermission,
    hasAllPermissions,
    getUserName, 
    getAnnoFiscal 
  } = useAuthUtils();
  
  // Verificaciones de permisos (Admin automáticamente tiene todo)
  const esAdministrador = isAdmin();
  const puedeVerReportes = hasSpecificPermission(SisCatPermisos.Reportes);
  const puedeEditarAlgo = hasAnyPermission([
    SisCatPermisos.Alta, 
    SisCatPermisos.Modificar
  ]);
  
  return (
    <div>
      {esAdministrador && <AdminPanel />}
      {puedeVerReportes && <ReportesSection />}
      {puedeEditarAlgo && <EditButtons />}
    </div>
  );
}
```

## 🛠 Configuración de Desarrollo

### Instalación

```bash
npm install
```

### Ejecutar en Desarrollo

```bash
npm run dev
```

La aplicación estará disponible en `http://localhost:5173/siscat`

### Construir para Producción

```bash
npm run build
```

### Vista Previa de Producción

```bash
npm run preview
```

## 🌐 Configuración de Hosting

Para hostear el proyecto en un path específico del dominio (necesario para IIS con alias name):

1. **vite.config.ts**: Configurar el `base` path según el ambiente:
   ```ts
   base: env.NODE_ENV === 'development' ? '/siscat' : './',
   ```

2. **Configuración de rutas**: El sistema automáticamente detecta el base path usando `getBasePath()`.

## 📊 Herramientas de Desarrollo

- **ESLint** - Linting de código
- **React Query Devtools** - Debugging de queries
- **TanStack Router Devtools** - Debugging de routing
- **Toast Notifications** - Notificaciones de usuario

## 🔧 Scripts Disponibles

```bash
npm run dev      # Servidor de desarrollo
npm run build    # Construir para producción
npm run lint     # Ejecutar linter
npm run preview  # Vista previa de build
```

## 📝 Notas Importantes

- La autenticación es temporal y solo acepta `admin/admin`
- Los datos se obtienen desde la configuración real de la base de datos
- El año fiscal se actualiza automáticamente desde el servidor
- La aplicación maneja automáticamente los errores de conexión
- Todas las rutas privadas requieren autenticación válida
- **Los administradores tienen acceso total automático a toda la aplicación**

## 📚 Documentación Adicional

- [**SISTEMA_PERMISOS.md**](./SISTEMA_PERMISOS.md) - Guía completa del sistema de permisos
- [**MEJORAS_IMPLEMENTADAS.md**](./MEJORAS_IMPLEMENTADAS.md) - Registro de mejoras realizadas

## 🧪 Componente de Debug

Para verificar permisos durante desarrollo:

```tsx
import { PermissionDemo } from '@/components/permission-demo';

// Muestra información completa del usuario y sus permisos
<PermissionDemo />
``` 