# Configuración de Proxy para Mapas - Solución CORS

## 🚫 Problema
Durante el desarrollo, el navegador bloquea las peticiones del frontend (`http://localhost:5173`) al servidor de mapas (`https://186.1.2.117/MapServer/`) debido a la política CORS (Cross-Origin Resource Sharing).

## ✅ Solución Implementada

### 1. **Proxy de Vite (Desarrollo)**
Se configuró un proxy en `vite.config.ts` que redirige las peticiones:

```typescript
server: {
    proxy: {
        '/mapserver': {
            target: 'https://186.1.2.117',
            changeOrigin: true,
            secure: false,
            rewrite: (path) => path.replace(/^\/mapserver/, '/MapServer')
        }
    }
}
```

**Cómo funciona:**
- Frontend hace petición a: `http://localhost:5173/mapserver/Tile/GetNamedECWTileFromUTM`
- Vite proxy la redirige a: `https://186.1.2.117/MapServer/Tile/GetNamedECWTileFromUTM`
- El navegador ve la petición como same-origin ✅

### 2. **Configuración Dual de Entornos**

**Desarrollo (`config.development.json`):**
```json
{
    "API_BASE_URL": "https://localhost:5032",
    "MAP_URL": "/mapserver/"
}
```

**Producción (`config.json`):**
```json
{
    "API_BASE_URL": "https://localhost:5032", 
    "MAP_URL": "https://186.1.2.117/MapServer/"
}
```

### 3. **Detección Automática de Entorno**
El sistema detecta automáticamente si está en desarrollo (`import.meta.env.DEV`) y carga la configuración apropiada.

## 🚀 Uso

### Para Desarrollo:
```bash
npm run dev
# o
bun run dev
```
- Usa automáticamente `/mapserver/` (proxy)
- Sin problemas de CORS ✅

### Para Producción:
```bash
npm run build && npm run preview
```
- Usa automáticamente `https://186.1.2.117/MapServer/`
- Debe configurarse CORS en el servidor real

## 🔧 Debugging

El sistema incluye logs para debugging:
- `🔧 Cargando configuración desde: config.development.json (isDev: true)`
- `✅ Configuración cargada exitosamente. MAP_URL: /mapserver/`

En la consola del navegador también verás:
- `Sending Request to the Target: GET /mapserver/Tile/...`
- `Received Response from the Target: 200 /mapserver/Tile/...`

## ⚙️ Configuración del Proxy

| Opción | Valor | Descripción |
|--------|-------|-------------|
| `target` | `https://186.1.2.117` | Servidor de destino |
| `changeOrigin` | `true` | Cambia el header Origin |
| `secure` | `false` | Permite certificados SSL no válidos |
| `rewrite` | Función | Convierte `/mapserver` → `/MapServer` |

## 🏗️ Alternativas Consideradas

1. **CORS Headers en el servidor** - No tenemos control
2. **Browser flags** - No es una solución de desarrollo
3. **Proxy de Vite** - ✅ **Implementada - Mejor opción**
4. **Backend proxy** - Más complejo innecesariamente

## 📝 Notas Importantes

- Esta solución **solo funciona en desarrollo**
- En producción, el servidor de mapas debe configurar CORS apropiadamente
- El proxy es transparente para el código de la aplicación
- No hay cambios necesarios en el componente `MapPane.tsx`
