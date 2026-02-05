# ADR-001: Integración de SCN5.ReportsLibrary como Git Subtree

## 🎯 **Contexto y Problema**

El proyecto SisCatV5Api requiere la librería de reportes **SCN5.ReportsLibrary** que se encuentra en un repositorio externo. El problema principal es que:

- ❌ La persona encargada del deployment **no tiene acceso** al repositorio de reportes
- ❌ Inicialmente se clonó manualmente dentro de la solución
- ❌ Se necesita una forma de mantener la librería actualizada sin dependencias externas

## 🤔 **Alternativas Evaluadas**

### **1. Clonación Manual**
```bash
git clone https://github.com/joannacamos/SCN5.ReportsLibrary.git
rm -rf SCN5.ReportsLibrary/.git
git add . && git commit -m "Agregar reportes"
```
- ✅ **Pros:** Setup inmediato, sin comandos nuevos
- ❌ **Contras:** No preserva historial, actualizaciones 100% manuales, riesgo de olvidos

### **2. Git Submodule**
```bash
git submodule add https://github.com/joannacamos/SCN5.ReportsLibrary.git SCN5.ReportsLibrary
```
- ✅ **Pros:** Mantiene repos separados, historial intacto
- ❌ **Contras:** Requiere acceso al repo externo, complejidad en CI/CD y clones recursivos

### **3. Git Subtree** ⭐ **SELECCIONADO**
```bash
git subtree add --prefix=SCN5.ReportsLibrary https://github.com/joannacamos/SCN5.ReportsLibrary.git master --squash
```
- ✅ **Pros:** Historial integrado, comando único para actualizaciones, evita repos anidados
- ✅ **Pros:** No requiere acceso externo para deployment
- ❌ **Contras:** Requiere aprendizaje mínimo de git subtree

## ✅ **Decisión Tomada**

**Utilizar Git Subtree** para integrar SCN5.ReportsLibrary en el repositorio principal.

### **Razones:**
1. 🚀 **Deployment independiente:** No requiere acceso al repo externo
2. 🔄 **Actualizaciones controladas:** Un solo comando para sincronizar
3. 📚 **Historial integrado:** Mantiene trazabilidad (opcional con --squash)
4. 🧹 **Repositorio limpio:** Evita la complejidad de submodules

## 🛠️ **Implementación Ejecutada**

### **Comando Principal Utilizado:**
```bash
git subtree add --prefix=SCN5.ReportsLibrary https://github.com/joannacamos/SCN5.ReportsLibrary.git master --squash
```

### **Parámetros Explicados:**
- `--prefix=SCN5.ReportsLibrary`: Define la carpeta destino dentro del repositorio
- `https://github.com/joannacamos/SCN5.ReportsLibrary.git`: URL del repositorio remoto
- `master`: Rama del repositorio remoto (no usa 'main' sino 'master')
- `--squash`: Combina todo el historial en un solo commit para mantener limpieza

### **Estructura Resultante:**
```
SisCatV5Api/
├── .git/
├── SisCatV5Api.sln
├── SisCatV5Api/
├── Contracts/
├── Entities/
├── Services/
├── Cache/
├── Utils/
├── sis-cat-v5-web-app/
└── SCN5.ReportsLibrary/          ← ✅ Integrado como subtree
    ├── NET8/
    │   └── SCN5.Reports/
    │       └── SCN5.Reports.csproj
    └── ... (resto de archivos)
```

## 🔄 **Flujo de Actualización Futuro**

### **Para actualizar cuando haya cambios en el repositorio original:**

```bash
# 1. Fetch cambios del remoto
git fetch origin

# 2. Pull cambios del subtree
git subtree pull --prefix=SCN5.ReportsLibrary https://github.com/joannacamos/SCN5.ReportsLibrary.git master --squash
```

### **Script de Automatización (PowerShell):**

Crear archivo `scripts/update-reports.ps1`:

```powershell
param(
    [string]$RemoteUrl = "https://github.com/joannacamos/SCN5.ReportsLibrary.git",
    [string]$Branch = "master",
    [string]$Prefix = "SCN5.ReportsLibrary"
)

Write-Host "🔄 Actualizando subtree '$Prefix' desde '$RemoteUrl' ($Branch)..." -ForegroundColor Cyan
Write-Host "📂 Ejecutando fetch..." -ForegroundColor Yellow
git fetch origin

Write-Host "⬇️ Ejecutando subtree pull..." -ForegroundColor Yellow
git subtree pull --prefix=$Prefix $RemoteUrl $Branch --squash

if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ Actualización completada exitosamente" -ForegroundColor Green
} else {
    Write-Host "❌ Error durante la actualización" -ForegroundColor Red
    exit 1
}
```

**Uso:**
```bash
.\scripts\update-reports.ps1
```

## 📊 **Comparativa Final**

| Característica | Clonación Manual | Git Subtree ⭐ | Git Submodule |
|----------------|------------------|----------------|---------------|
| **Preservación de historial** | ❌ No | ✅ Sí (opcional) | ✅ Sí |
| **Facilidad de actualización** | ❌ Baja (manual) | ✅ Alta (comando único) | 🟡 Media |
| **Deployment independiente** | ✅ Sí | ✅ Sí | ❌ No |
| **Complejidad de setup** | ✅ Muy baja | ✅ Baja | 🟡 Media |
| **Riesgo de repos anidados** | 🟡 Medio | ✅ Nulo | ✅ Nulo |
| **Soporte de CI/CD** | ✅ Nativo | ✅ Nativo | 🟡 Requiere config |

## 🎯 **Consecuencias**

### **Positivas:**
- ✅ **Deployment simplificado:** No requiere credenciales adicionales
- ✅ **Actualizaciones controladas:** Proceso reproducible y documentado
- ✅ **Historial limpio:** Un commit por actualización (con --squash)
- ✅ **Integración nativa:** Compatible con todos los workflows de Git

### **Negativas:**
- 🟡 **Curva de aprendizaje:** El equipo debe conocer comandos de subtree
- 🟡 **Actualizaciones manuales:** Requiere ejecutar comando específico
- 🟡 **Tamaño del repo:** El repositorio principal crecerá con cada actualización

### **Mitigaciones:**
- 📚 **Documentación:** Este ADR y script automatizado
- 🤖 **Automatización:** Script PowerShell para simplificar actualizaciones
- 📅 **Proceso definido:** Actualizaciones programadas en releases

## 📋 **Checklist de Verificación**

Para confirmar que la integración fue exitosa:

- [ ] ✅ La carpeta `SCN5.ReportsLibrary` existe en la raíz del proyecto
- [ ] ✅ El archivo `SCN5.ReportsLibrary/NET8/SCN5.Reports/SCN5.Reports.csproj` existe
- [ ] ✅ La solución `SisCatV5Api.sln` referencia correctamente el proyecto de reportes
- [ ] ✅ El build de la solución completa es exitoso
- [ ] ✅ No existen carpetas `.git` anidadas en `SCN5.ReportsLibrary`
- [ ] ✅ El historial de Git muestra el commit de subtree add

## 🚀 **Próximos Pasos**

1. **Crear script de automatización** (`scripts/update-reports.ps1`)
2. **Documentar en README principal** el proceso de actualización
3. **Incluir en pipeline CI/CD** verificación de build con reportes
4. **Programar actualizaciones** regulares (mensual/por release)
5. **Capacitar al equipo** en el uso de git subtree

## 📚 **Referencias**

- [Git Subtree Documentation](https://git-scm.com/docs/git-subtree)
- [Repositorio Original: SCN5.ReportsLibrary](https://github.com/joannacamos/SCN5.ReportsLibrary.git)
- [Guía de ADR](https://adr.github.io/)

---

**Fecha:** 2025-08-04  
**Autor:** Juan Antonio (Desarrollador Senior)  
**Estado:** ✅ Implementado  
**Revisión:** Pendiente
