# 🌐 Configuración de URLs Dinámicas para Despliegue IIS

## 📋 Resumen del Sistema

El proyecto **SisCatV5Api** implementa un sistema de URLs dinámicas que permite el despliegue tanto en desarrollo local como en producción con IIS, utilizando prefijos de ruta dinámicos. Esta configuración permite que la aplicación funcione correctamente independientemente de la estructura de URLs del servidor.

## 🏗️ Arquitectura de URLs

### **Frontend (React + TypeScript)**
- **Desarrollo**: `http://localhost:5173/siscat`
- **Producción**: `https://servidor.com/siscat` (o cualquier prefijo)

### **Backend (ASP.NET Core 8.0)**
- **Desarrollo**: `https://localhost:5032`
- **Producción**: `https://servidor.com/siscat` (mismo dominio que frontend)

### **Proxy de Mapas**
- **Desarrollo**: `/mapserver` → `https://186.1.2.117/MapServer`
- **Producción**: `https://186.1.2.117/MapServer/` (directo)

## 🔧 Implementación Técnica

### **1. Configuración del Frontend (Vite)**

#### **A. Base Path Dinámico** (`vite.config.ts`)
```typescript
export default defineConfig({
    // Base path dinámico basado en el entorno
    base: env.NODE_ENV === 'development' ? '/siscat' : './',
    // ...resto de configuración
});
```

#### **B. Router Configuration** (`main.tsx`)
```typescript
const basePath = getBasePath();
console.log('main basepath', basePath);

const router = createRouter({
   routeTree,
   basepath: basePath, // Usa la función dinámica
   context: {
       queryClient,
   },
   defaultPreload: 'intent',
   defaultPreloadStaleTime: 0,
});
```

### **2. Utilidades de Path Dinámico** (`path-utils.ts`)

#### **A. Extracción del Base Path**
```typescript
export function getBasePath(): string {
  const parts = window.location.pathname.split('/');
  return parts[1] ? `/${parts[1]}` : '';
}
// Ejemplo: https://servidor.com/siscat/propiedades → "/siscat"
```

#### **B. URL de la Aplicación**
```typescript
export function getAppUrl(): string {
  return `${window.location.origin}${getBasePath()}`;
}
// Ejemplo: https://servidor.com/siscat
```

#### **C. Backend URL Dinámico**
```typescript
export function getBackendUrl(): string {
  const backendBaseURL = import.meta.env.PROD ? getAppUrl() : 'https://localhost:5032';
  console.log('Backend Base URL:', backendBaseURL);
  return backendBaseURL;
}
```

#### **D. URLs de Assets**
```typescript
export function getImageUrl(imageName: string): string {
  const imageUrl = `${getAppUrl()}/${imageName}`;
  console.log('Base App URL:', getAppUrl(), 'Image URL:', imageUrl);
  return imageUrl;
}
```

### **3. Sistema de Configuración Dual**

#### **A. Configuración de Desarrollo** (`config.development.json`)
```json
{
    "API_BASE_URL": "https://localhost:5032",
    "MAP_URL": "/mapserver/"
}
```

#### **B. Configuración de Producción** (`config.json`)
```json
{
    "API_BASE_URL": "https://localhost:5032",
    "MAP_URL": "https://186.1.2.117/MapServer/"
}
```

#### **C. Cargador de Configuración Inteligente** (`config/index.ts`)
```typescript
export const loadConfig = async (): Promise<AppConfig> => {
    if (cachedConfig) return cachedConfig;

    // Determinar archivo basado en entorno
    const isDevelopment = import.meta.env.DEV;
    const configFile = isDevelopment ? 'config.development.json' : 'config.json';
    
    console.log(`🔧 Cargando configuración desde: ${configFile} (isDev: ${isDevelopment})`);
    
    const response = await fetch(`${getAppUrl()}/${configFile}`);

    if (!response.ok) {
        // Fallback a configuración de producción si falla desarrollo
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
    
    // Validaciones de configuración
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
```

### **4. Configuración del Backend (ASP.NET Core)**

#### **A. Configuración IIS** (`Program.cs`)
```csharp
// Configuración para manejar headers forwarded de proxy/IIS
app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.All
});

// CORS configurado para permitir todos los orígenes
app.UseCors("CorsPolicy");

// Fallback para SPA - redirige todo al frontend
app.MapFallbackToFile("/index.html");
```

#### **B. Extensiones de Servicio** (`ServiceExtensions.cs`)
```csharp
public static void ConfigureCors(this IServiceCollection services)
{
    services.AddCors(options =>
    {
        options.AddPolicy("CorsPolicy",
            builder => builder.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
    });
}

public static void ConfigureIISIntegration(this IServiceCollection services)
{
    services.Configure<IISOptions>(options =>
    {
        options.AutomaticAuthentication = false;
    });

    services.Configure<IISServerOptions>(options =>
    {
        options.AutomaticAuthentication = false;
    });
}
```

### **5. Proxy de Desarrollo para CORS** (`vite.config.ts`)
```typescript
server: {
    proxy: {
        // Proxy para el servidor de mapas en desarrollo local
        '/mapserver': {
            target: 'https://186.1.2.117',
            changeOrigin: true,
            secure: false, // Para manejar certificados SSL autofirmados
            rewrite: (path) => path.replace(/^\/mapserver/, '/MapServer'),
            configure: (proxy, _options) => {
                proxy.on('error', (err, _req, _res) => {
                    console.log('Proxy error:', err);
                });
                proxy.on('proxyReq', (proxyReq, req, _res) => {
                    console.log('Sending Request to the Target:', req.method, req.url);
                });
                proxy.on('proxyRes', (proxyRes, req, _res) => {
                    console.log('Received Response from the Target:', proxyRes.statusCode, req.url);
                });
            }
        }
    }
}
```

## 📁 Estructura de Archivos de Configuración

```
SisCatV5Api/
├── 🎯 Backend (ASP.NET Core)
│   ├── Program.cs                          # Configuración principal del servidor
│   ├── Extensions/ServiceExtensions.cs     # Extensiones para IIS y CORS
│   ├── Properties/launchSettings.json      # Configuración de desarrollo
│   ├── appsettings.json                    # Configuración de producción
│   └── appsettings.Development.json        # Configuración específica de desarrollo
│
└── 🎯 Frontend (React + Vite)
    ├── vite.config.ts                      # Configuración de Vite con base path y proxy
    ├── src/
    │   ├── main.tsx                        # Configuración del router con base path
    │   └── lib/
    │       ├── config/index.ts             # Sistema de carga de configuración dual
    │       └── utils/
    │           ├── path-utils.ts           # Utilidades para URLs dinámicas
    │           └── get-image-url.ts        # Utilidades para assets
    └── public/
        ├── config.json                     # Configuración de producción
        └── config.development.json         # Configuración de desarrollo
```

## 🚀 Guía de Despliegue

### **1. Desarrollo Local**

#### **Backend:**
```bash
cd SisCatV5Api
dotnet run
# Se ejecuta en https://localhost:5032
```

#### **Frontend:**
```bash
cd sis-cat-v5-web-app
npm run dev
# Se ejecuta en http://localhost:5173/siscat
```

### **2. Producción en IIS**

#### **A. Preparación del Build**
```bash
# Backend - Publicar
dotnet publish -c Release -o ./publish

# Frontend - Build
npm run build
# Genera archivos en dist/
```

#### **B. Configuración de IIS**

1. **Crear Aplicación en IIS:**
   - Sitio: `Default Web Site`
   - Aplicación: `siscat`
   - Ruta física: `C:\inetpub\wwwroot\siscat`

2. **Estructura de Carpetas:**
   ```
   C:\inetpub\wwwroot\siscat/
   ├── 📁 Backend files (ASP.NET Core)
   ├── 📁 Frontend files (React build)
   ├── 📄 web.config
   └── 📄 config.json
   ```

3. **Configuración web.config:**
   ```xml
   <?xml version="1.0" encoding="utf-8"?>
   <configuration>
     <system.webServer>
       <handlers>
         <add name="aspNetCore" path="*" verb="*" modules="AspNetCoreModuleV2" resourceType="Unspecified" />
       </handlers>
       <aspNetCore processPath="dotnet" arguments=".\SisCatV5Api.dll" stdoutLogEnabled="false" stdoutLogFile=".\logs\stdout" />
       <rewrite>
         <rules>
           <rule name="SPA Routes" stopProcessing="true">
             <match url=".*" />
             <conditions logicalGrouping="MatchAll">
               <add input="{REQUEST_FILENAME}" matchType="IsFile" negate="true" />
               <add input="{REQUEST_FILENAME}" matchType="IsDirectory" negate="true" />
               <add input="{REQUEST_URI}" pattern="^/(api)" negate="true" />
             </conditions>
             <action type="Rewrite" url="/index.html" />
           </rule>
         </rules>
       </rewrite>
     </system.webServer>
   </configuration>
   ```

## 🔍 Flujo de Resolución de URLs

### **Ejemplo de URL: `https://servidor.com/siscat/propiedades/buscar`**

1. **Browser** → `https://servidor.com/siscat/propiedades/buscar`
2. **IIS** → Detecta que es una SPA route, reescribe a `/siscat/index.html`
3. **React Router** → `getBasePath()` extrae `/siscat` del pathname
4. **TanStack Router** → Configura basepath como `/siscat`
5. **Navegación interna** → Funciona correctamente con prefijo

### **Ejemplo de llamada al API:**
1. **Frontend** → `getBackendUrl()` devuelve `https://servidor.com/siscat`
2. **Request** → `https://servidor.com/siscat/Property/search`
3. **IIS** → Detecta `/api`, enruta al ASP.NET Core
4. **Backend** → Procesa la request y devuelve respuesta

### **Ejemplo de carga de assets:**
1. **Frontend** → `getImageUrl('logo.png')` 
2. **Resolución** → `https://servidor.com/siscat/logo.png`
3. **IIS** → Sirve el archivo estático del frontend

## ✅ Ventajas del Sistema

### **🎯 Flexibilidad de Despliegue**
- ✅ Funciona en cualquier subcarpeta/prefijo
- ✅ No requiere recompilación por cambio de URL
- ✅ Autodescubrimiento de rutas

### **🔧 Configuración Inteligente**
- ✅ Configuración dual desarrollo/producción
- ✅ Fallback automático de configuración
- ✅ Validación de configuración requerida

### **🌐 Compatibilidad Completa**
- ✅ Compatible con IIS y subdirectorios
- ✅ Manejo correcto de assets estáticos
- ✅ Rutas de API dinámicas
- ✅ CORS correctamente configurado

### **📱 Experiencia de Usuario**
- ✅ URLs limpias y consistentes
- ✅ Navegación por browser funcionando
- ✅ Recarga de página preserva estado
- ✅ Compartir enlaces funciona correctamente

## 🐛 Troubleshooting

### **Problema: Assets no cargan**
```javascript
// Verificar que getImageUrl está siendo usado
const imageUrl = getImageUrl('logo.png');
console.log('Image URL:', imageUrl);
```

### **Problema: API calls fallan**
```javascript
// Verificar URL del backend
const backendUrl = getBackendUrl();
console.log('Backend URL:', backendUrl);
```

### **Problema: Router no funciona**
```javascript
// Verificar base path
const basePath = getBasePath();
console.log('Base Path:', basePath);
```

### **Problema: Configuración no carga**
```javascript
// Verificar en Network tab del browser
// Debe cargar config.json o config.development.json
```

## 📝 Notas de Mantenimiento

1. **Actualizar URLs de mapas**: Modificar `config.json` y `config.development.json`
2. **Cambiar puerto de desarrollo**: Actualizar `getBackendUrl()` en `path-utils.ts`
3. **Nuevo entorno**: Crear nuevo archivo de configuración y actualizar `loadConfig()`
4. **Debugging**: Activar console.logs en `path-utils.ts` temporalmente

---

> 💡 **Tip**: Este sistema permite desplegar la aplicación en cualquier estructura de URLs sin modificar código, simplemente actualizando la configuración IIS y los archivos de configuración JSON.
