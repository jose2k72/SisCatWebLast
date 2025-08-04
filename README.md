# SisCatV5Api

Sistema Integral de Catastro versión 5 - API desarrollada con ASP.NET Core 8.0 y frontend React con TypeScript.

## 🏛️ Descripción General

SisCatV5Api es un sistema integral de gestión catastral que proporciona funcionalidades completas para el manejo de información de propiedades, cálculo de impuestos sobre bienes inmuebles (IBI), generación de reportes estadísticos avanzados, y procesamiento de datos catastrales municipales.

**Características principales:**
- 🏢 Gestión completa de propiedades urbanas y rurales
- 💰 Cálculo automático de impuestos (IBI) y avalúos
- 📊 Reportes estadísticos detallados por barrios y sectores
- 🗺️ Visualización cartográfica de propiedades
- 👥 Sistema de autenticación y permisos
- 📄 Generación de reportes PDF personalizados

## 🏗️ Arquitectura de la Solución

La solución está organizada en múltiples proyectos siguiendo principios de Clean Architecture:

### **Backend (.NET 8.0)**
- **SisCatV5Api** - Proyecto principal de la API que aloja controladores y sirve como punto de entrada
- **Contracts** - Interfaces que definen servicios y repositorios
- **Entities** - Modelos de datos, DTOs y objetos de parámetros
- **Services (DapperQueries)** - Implementación de acceso a datos usando Dapper ORM
- **GlobalFilters (Nomenclators)** - Filtros globales y gestión de nomenclaturas
- **Cache** - Mecanismos de caché para mejorar el rendimiento
- **Utils** - Funciones utilitarias y helpers
- **SCN5.Reports** - Librería externa para generación de reportes

### **Frontend (React + TypeScript)**
- **sis-cat-v5-web-app** - Aplicación SPA desarrollada con Vite, React 18, TypeScript y Material UI

## 🎯 Funcionalidades de la API

### **PropertyController**
Gestión integral de propiedades:
- 🔍 Búsquedas avanzadas (por propietario, contribuyente, código catastral)
- 📍 Búsquedas geoespaciales con criterios múltiples
- 🏠 Obtención de detalles completos de propiedades
- 🗺️ Visualización cartográfica en mapas interactivos

### **StaticsController**
Estadísticas y análisis de datos:
- 📈 Estadísticas de IBI (Impuesto sobre Bienes Inmuebles)
- 💳 Análisis de deudas y morosidad
- 🏗️ Datos CBU (Valor Base Catastral) para terrenos y edificaciones
- 📅 Histórico de propiedades y cambios físicos

### **BarrioStaticsController**
Estadísticas específicas por barrios y sectores:
- 🏘️ Resúmenes por barrios/sectores
- 💰 Información de IBI por barrio
- 🌍 Datos de terrenos por barrio
- 🏢 Información de edificaciones por barrio
- 📊 Estadísticas de deudas por sector

### **IdsGroupStaticsController**
Operaciones grupales para múltiples propiedades:
- 📋 Información general para grupos de propiedades
- 💼 Datos de IBI para grupos seleccionados
- 🌐 Información de terrenos para grupos
- 🏗️ Datos de edificaciones para grupos
- 📉 Información de deudas para grupos

### **NomenclatorsController**
Gestión de datos de referencia:
- 🏘️ Barrios y distritos
- 🔲 Manzanas
- 🏠 Estados de propiedades
- 📝 Nomenclaturas del sistema

### **ReportController**
Generación de reportes:
- 📄 Creación de reportes PDF personalizados
- ⬇️ Descarga de reportes generados
- 📊 Reportes estadísticos especializados

### **AuthController**
Sistema de autenticación (temporal):
- 🔐 Login con credenciales (admin/admin)
- ⚙️ Configuración de usuario con año fiscal
- 🔒 Control de acceso básico

## 🛠️ Tecnologías y Características Técnicas

### **Backend Stack**
- **ASP.NET Core 8.0** - Framework web principal
- **Dapper ORM** - Micro-ORM para acceso a datos de alto rendimiento
- **SQL Server** - Base de datos principal
- **Serilog** - Logging estructurado avanzado
- **Swagger/OpenAPI** - Documentación interactiva de la API

### **Frontend Stack**
- **React 18** - Librería de interfaz de usuario
- **TypeScript** - Tipado estático para JavaScript
- **Vite** - Herramienta de construcción y desarrollo rápido
- **Material UI (MUI)** - Sistema de componentes de diseño
- **TanStack Router** - Routing avanzado
- **TanStack Query** - Gestión de estado del servidor
- **Axios** - Cliente HTTP
- **OpenLayers** - Mapas interactivos y GIS

### **Seguridad y Rendimiento**
- 🛡️ Configuración de políticas CORS
- 🔧 Integración con IIS
- ⚡ Middleware de manejo de excepciones personalizado
- 💾 Sistema de caché implementado
- 🔄 Forwarded headers para proxy reverso

### **Documentación y Logging**
- 📚 Integración completa con Swagger/OpenAPI
- 📝 Documentación XML incluida en Swagger UI
- 🗒️ Logging con Serilog (consola y archivos)
- 📊 Logs estructurados con nivel de error para archivos

### **Integración Frontend**
- 🔄 SPA Proxy para desarrollo local
- 📁 Hosting de archivos estáticos
- 🌐 Fallback routing para SPA
- ⚙️ Configuración de desarrollo con Hot Reload

## ⚙️ Configuración del Proyecto

### **Configuraciones Específicas**
- 📄 Documentación XML habilitada (warning 1591 suprimido)
- 🖥️ Soporte para plataformas AnyCPU y x64
- 🛠️ Middleware personalizado para manejo de excepciones
- 🗄️ Conexión a SQL Server configurada
- 📂 Directorio de logs automático

### **Variables de Entorno**
- `ConnectionStrings:SQLDB` - Cadena de conexión principal
- `ConnectionStrings:CatalogReportConnectionString` - Conexión para reportes
- Configuración de Serilog para logging estructurado

## 📦 Dependencias Principales

### **Backend (NuGet Packages)**
- **Microsoft.AspNetCore.SpaProxy** (8.0.11) - Integración SPA para desarrollo
- **Serilog.AspNetCore** (8.0.3) - Logging avanzado
- **Serilog.Sinks.Console** (6.0.0) - Salida de logs a consola
- **Serilog.Sinks.File** (6.0.0) - Salida de logs a archivos
- **Swashbuckle.AspNetCore** (6.2.3) - Swagger/OpenAPI
- **NextjsStaticHosting.AspNetCore** (0.9.3-preview) - Hosting del frontend
- **Slapper.AutoMapper** (2.0.5) - Mapeo de objetos
- **Dapper** (2.1.35) - Micro-ORM
- **Dapper.Contrib** (2.0.78) - Extensiones de Dapper
- **Microsoft.Data.SqlClient** (5.2.2) - Proveedor SQL Server

### **Frontend (NPM Packages)**
- **@mui/material** & **@mui/icons-material** - Material UI components
- **@tanstack/react-query** & **@tanstack/react-router** - Estado y routing
- **axios** - Cliente HTTP
- **ol** & **ol-ext** - OpenLayers para mapas
- **recharts** - Gráficos y visualizaciones
- **react-pdf-viewer** - Visualización de PDFs
- **framer-motion** - Animaciones
- **react-toastify** - Notificaciones

## 🚀 Guía de Inicio (Visual Studio 2022)

### **Prerrequisitos**
- 🖥️ **Visual Studio 2022** (versión 17.2 o superior)
- 🔧 **.NET 8.0 SDK** instalado
- 🗄️ **SQL Server** (local o remoto)
- 📦 **Node.js** (versión 18+ para el frontend)
- 🧶 **Bun** (opcional, como alternativa a npm)

### **Pasos de Instalación**

1. **Clonar el repositorio**
   ```bash
   git clone [URL_DEL_REPOSITORIO]
   cd SisCatV5Api
   ```

2. **Abrir en Visual Studio 2022**
   - Abrir el archivo `SisCatV5Api.sln`
   - Visual Studio restaurará automáticamente los paquetes NuGet

3. **Configurar la base de datos**
   - Editar `appsettings.json` en el proyecto `SisCatV5Api`
   - Configurar la cadena de conexión `SQLDB`
   - Asegurar acceso a la base de datos `SISCAT_V5`

4. **Configurar el frontend** (en carpeta `sis-cat-v5-web-app`)
   ```bash
   # Instalar dependencias con npm
   npm install
   
   # O usar Bun (recomendado)
   bun install
   ```

5. **Ejecutar el proyecto**
   - Establecer `SisCatV5Api` como proyecto de inicio
   - Presionar **F5** o **Ctrl+F5** para ejecutar
   - La API estará disponible en `https://localhost:5032`
   - El frontend se iniciará automáticamente en `http://localhost:5173`

### **URLs de Desarrollo**
- **API Backend:** `https://localhost:5032/swagger/index.html`
- **Frontend SPA:** `http://localhost:5173`
- **Health Check:** `https://localhost:5032/health`

### **Credenciales de Prueba**
- **Usuario:** `admin`
- **Contraseña:** `admin`

## 📚 **Gestión de Dependencias Externas**

### **SCN5.ReportsLibrary (Git Subtree)**
El proyecto incluye la librería de reportes como un Git Subtree para independizar el deployment:

```bash
# Actualizar librería de reportes
.\scripts\update-reports.ps1

# Ver documentación completa
# docs/adr/ADR-001-subtree-scn5-reports.md
# docs/SUBTREES_GUIDE.md
```

**Beneficios:**
- ✅ **Deployment independiente** - No requiere acceso al repo externo
- ✅ **Actualizaciones automatizadas** - Script PowerShell incluido
- ✅ **Documentación completa** - ADR y guías de uso

## 📁 Estructura Detallada del Workspace

```
SisCatV5Api/
├── 📁 SisCatV5Api/              # Proyecto principal de la API
│   ├── Controllers/             # Controladores de la API
│   ├── Extensions/              # Extensiones de servicios
│   ├── Middleware/              # Middleware personalizado
│   ├── Loggers/                 # Configuración de logging
│   └── Program.cs               # Punto de entrada
├── 📁 Contracts/                # Interfaces y contratos
├── 📁 Entities/                 # Modelos de datos
│   ├── Models/                  # Entidades de base de datos
│   ├── NonPersistentTypes/      # DTOs y tipos no persistentes
│   └── Parameters/              # Parámetros de consulta
├── 📁 Services/                 # Capa de acceso a datos (Dapper)
├── 📁 GlobalFilters/            # Filtros y nomenclaturas
├── 📁 Cache/                    # Servicios de caché
├── 📁 Utils/                    # Utilidades compartidas
├── 📁 SCN5.ReportsLibrary/      # 🔄 Git Subtree - Librería de reportes
│   └── NET8/SCN5.Reports/       # Proyecto de reportes integrado
├── 📁 sis-cat-v5-web-app/       # Frontend React + TypeScript
│   ├── src/
│   │   ├── components/          # Componentes reutilizables
│   │   ├── lib/
│   │   │   ├── api/            # Servicios de API
│   │   │   ├── contexts/       # Contextos de React
│   │   │   ├── hooks/          # Hooks personalizados
│   │   │   └── types/          # Tipos TypeScript
│   │   └── routes/             # Páginas y rutas
│   └── package.json
├── 📁 docs/                     # Documentación del proyecto
│   ├── adr/                     # Architecture Decision Records
│   └── SUBTREES_GUIDE.md        # Guía de gestión de subtrees
├── 📁 scripts/                  # Scripts de automatización
│   └── update-reports.ps1       # Script de actualización de reportes
└── SisCatV5Api.sln             # Archivo de solución
```

## 🔧 Notas de Desarrollo

### **Configuración de Logs**
- 📂 Los logs de error se almacenan en el directorio `Logs/`
- 🗂️ Rotación diaria automática de archivos de log
- ⚠️ Solo errores se escriben a archivo, información general va a consola
- 📊 Logging estructurado con Serilog para mejor análisis

### **Configuración de Mapas y CORS**
- 🗺️ **Proxy de Vite configurado** para desarrollo sin problemas de CORS
- 🔧 **Configuración dual**: `config.development.json` (desarrollo) y `config.json` (producción)
- 🌐 **Detección automática** de entorno (desarrollo vs producción)
- 📍 **Servidor de mapas**: `https://186.1.2.117/MapServer/`
- 🔄 **URL de desarrollo**: `/mapserver/` (a través del proxy)
- 📚 Ver `sis-cat-v5-web-app/CORS_PROXY_SETUP.md` para detalles técnicos

### **API y Respuestas**
- ✅ La API está configurada para retornar códigos de estado HTTP apropiados
- 📚 Swagger UI disponible tanto en desarrollo como en producción
- 🔄 Middleware de manejo de excepciones global implementado
- 🌐 CORS configurado para permitir todos los orígenes (desarrollo)

### **Base de Datos**
- 🗄️ El sistema utiliza **Dapper** en lugar de Entity Framework para rendimiento optimizado
- ⚡ Consultas SQL optimizadas para grandes volúmenes de datos catastrales
- 🔗 Conexión configurada para `SISCAT_V5` en SQL Server
- 📊 Soporte para múltiples resultados activos (MultipleActiveResultSets=True)

### **Rendimiento y Escalabilidad**
- 💾 Sistema de caché implementado para consultas frecuentes
- 🔄 Pool de conexiones optimizado para SQL Server
- ⚡ Arquitectura orientada a microservicios con proyectos separados
- 📈 Preparado para escalamiento horizontal

## 🌐 Desarrollo del Frontend

### **Tecnologías Frontend**
- ⚛️ **React 18** con **TypeScript** para tipado fuerte
- 🎨 **Material UI (MUI)** para componentes de interfaz consistentes
- 🚀 **Vite** como bundler para desarrollo rápido
- 🗺️ **OpenLayers** para funcionalidades GIS y mapas interactivos
- 📊 **Recharts** para visualizaciones de datos
- 🔄 **TanStack Query** para gestión de estado del servidor

### **Configuración de Desarrollo**
- 📂 Ubicado en el directorio `sis-cat-v5-web-app/`
- 🧶 Utiliza **Bun** como gestor de paquetes (más rápido que npm)
- 🔄 Servidor de desarrollo en `http://localhost:5173`
- 🔥 Hot Module Replacement (HMR) habilitado
- 🔗 Proxy automático configurado hacia la API backend

### **Sistema de Autenticación Frontend**
- 🔐 Sistema completo de autenticación integrado
- 🔒 Rutas protegidas bajo `/_privates/`
- 👤 Contexto global de usuario y permisos
- 💾 Almacenamiento seguro en localStorage
- 🎯 Hooks personalizados para gestión de auth

### **Comandos de Desarrollo**
```bash
# En el directorio sis-cat-v5-web-app/
bun install          # Instalar dependencias
bun run dev         # Servidor de desarrollo
bun run build       # Build de producción
bun run preview     # Preview del build
```

## 🗺️ Funcionalidades GIS y Cartográficas

- 🌍 **OpenLayers** integrado para visualización de mapas
- 📍 Localización y visualización de propiedades en el mapa
- 🎯 Búsquedas geoespaciales avanzadas
- 🗂️ Capas de información catastral
- 📐 Herramientas de medición y análisis espacial

## 📊 Sistema de Reportes

- 📄 Generación de reportes PDF con **SCN5.Reports**
- 📈 Reportes estadísticos personalizables
- 🏘️ Análisis por barrios y sectores
- 💰 Reportes financieros de IBI y deudas
- ⬇️ Sistema de descarga de reportes generados

## 🔒 Seguridad y Autenticación

- 🔐 Sistema de autenticación temporal (admin/admin)
- 👥 Estructura preparada para múltiples roles y permisos
- 🛡️ Middleware de autenticación y autorización
- 🔒 Protección de rutas sensibles
- 📝 Logging de accesos y operaciones críticas

## 📚 Documentación Adicional

Para documentación detallada sobre aspectos específicos del proyecto:

- 📖 **[Índice de Documentación](./docs/INDEX.md)** - Navegación completa de toda la documentación
- 🌐 **[Configuración de URLs Dinámicas](./docs/DEPLOYMENT_URL_CONFIGURATION.md)** - Sistema completo para despliegue en IIS con prefijos dinámicos
- 📋 **[ADR-001: Git Subtree SCN5.ReportsLibrary](./docs/adr/ADR-001-subtree-scn5-reports.md)** - Decisión arquitectural sobre gestión de dependencias
- 🔄 **[Guía de Git Subtrees](./docs/SUBTREES_GUIDE.md)** - Procedimientos operacionales para manejo de dependencias externas
- ✅ **[Correcciones Implementadas](./sis-cat-v5-web-app/CORRECCIONES_FINALES_IMPLEMENTADAS.md)** - Historial detallado de mejoras y fixes

### Herramientas de Automatización
- 🤖 **[Script de Actualización de Reportes](./scripts/update-reports.ps1)** - Automatización completa para updates de SCN5.ReportsLibrary

---

**Desarrollado para sistemas de gestión catastral municipal con tecnologías modernas y escalables.**