# 📚 Guía de Subtrees - SisCatV5Api

## 🎯 **Propósito**

Esta guía documenta el uso de Git Subtrees en el proyecto SisCatV5Api para integrar dependencias externas sin requerir acceso a repositorios remotos durante el deployment.

## 🏗️ **Subtrees Configurados**

### **SCN5.ReportsLibrary**
- **📁 Carpeta:** `SCN5.ReportsLibrary/`
- **🌐 Repositorio:** `https://github.com/joannacamos/SCN5.ReportsLibrary.git`
- **🌿 Rama:** `master`
- **📄 ADR:** [ADR-001](docs/adr/ADR-001-subtree-scn5-reports.md)
- **📝 Propósito:** Librería de generación de reportes PDF

## 🚀 **Comandos Rápidos**

### **Actualizar SCN5.ReportsLibrary**
```bash
# Método 1: Script automatizado (recomendado)
.\scripts\update-reports.ps1

# Método 2: Comando manual
git fetch origin
git subtree pull --prefix=SCN5.ReportsLibrary https://github.com/joannacamos/SCN5.ReportsLibrary.git master --squash
```

### **Verificar estado de subtrees**
```bash
# Ver último commit del subtree
git log --oneline --grep="Merge commit" -n 5

# Verificar estructura de carpetas
ls SCN5.ReportsLibrary/

# Verificar que no hay repos anidados
find . -name ".git" -type d
```

## 🛠️ **Flujo de Trabajo**

### **Para Desarrolladores:**

1. **Trabajar normalmente** con el código en `SCN5.ReportsLibrary/`
2. **No modificar** archivos dentro de la carpeta subtree (son read-only conceptualmente)
3. **Para actualizaciones**, usar siempre el script o comando de subtree pull

### **Para Actualizaciones Regulares:**

```bash
# 1. Verificar estado limpio
git status

# 2. Crear backup (opcional)
git branch backup-antes-actualizar-reportes

# 3. Ejecutar actualización
.\scripts\update-reports.ps1

# 4. Verificar compilación
dotnet build

# 5. Commit si todo está OK
git add .
git commit -m "chore: actualizar SCN5.ReportsLibrary a última versión"
```

## 🎛️ **Script de Automatización**

### **Uso Básico:**
```bash
.\scripts\update-reports.ps1
```

### **Opciones Avanzadas:**
```bash
# Dry run (simulación)
.\scripts\update-reports.ps1 -DryRun

# Con output verbose
.\scripts\update-reports.ps1 -Verbose

# Rama específica
.\scripts\update-reports.ps1 -Branch "develop"

# Repositorio diferente
.\scripts\update-reports.ps1 -RemoteUrl "https://otro-repo.git"
```

### **Salidas del Script:**
- ✅ **Exit Code 0:** Actualización exitosa
- ❌ **Exit Code 1:** Error durante la actualización
- 🧪 **DryRun:** Simulación sin cambios reales

## 🔍 **Resolución de Problemas**

### **Error: "Working tree has modifications"**
```bash
# Revisar cambios pendientes
git status

# Stash o commit cambios antes de actualizar
git stash
.\scripts\update-reports.ps1
git stash pop
```

### **Error: "fatal: ambiguous argument 'refs/heads/master'"**
```bash
# El repositorio remoto cambió la rama por defecto
.\scripts\update-reports.ps1 -Branch "main"
```

### **Error: "Merge conflicts"**
```bash
# Resolver conflictos manualmente
git status
# Editar archivos conflictivos
git add .
git commit -m "resolve: conflictos en actualización de reportes"
```

### **Recuperación desde Backup**
```bash
# Listar ramas de backup
git branch | grep backup

# Restaurar desde backup
git checkout backup-reports-YYYYMMDD-HHMMSS
git checkout -b recovery-branch
git checkout main
git reset --hard recovery-branch
```

## 📋 **Checklist de Verificación**

Después de cada actualización:

- [ ] ✅ El directorio `SCN5.ReportsLibrary/` existe
- [ ] ✅ El archivo `SCN5.ReportsLibrary/NET8/SCN5.Reports/SCN5.Reports.csproj` existe
- [ ] ✅ No hay carpetas `.git` dentro de `SCN5.ReportsLibrary/`
- [ ] ✅ La solución compila sin errores: `dotnet build`
- [ ] ✅ Los tests pasan (si los hay): `dotnet test`
- [ ] ✅ El commit del subtree aparece en el historial: `git log --oneline -5`

## 🚨 **Qué NO Hacer**

### **❌ No hacer cambios directos en SCN5.ReportsLibrary/**
Los cambios se perderán en la próxima actualización.

### **❌ No usar git clone dentro de SCN5.ReportsLibrary/**
Esto crearía repositorios anidados y causaría problemas.

### **❌ No usar git submodule**
Ya decidimos usar subtree por las razones documentadas en el ADR.

### **❌ No eliminar la carpeta manualmente**
Usar siempre comandos de Git para manipular subtrees.

## 📚 **Recursos Adicionales**

### **Documentación:**
- [ADR-001: Decisión de usar Subtree](docs/adr/ADR-001-subtree-scn5-reports.md)
- [Git Subtree Manual](https://git-scm.com/docs/git-subtree)
- [Repositorio Original SCN5.ReportsLibrary](https://github.com/joannacamos/SCN5.ReportsLibrary)

### **Comandos de Referencia:**
```bash
# Añadir nuevo subtree
git subtree add --prefix=CARPETA URL RAMA --squash

# Actualizar subtree existente
git subtree pull --prefix=CARPETA URL RAMA --squash

# Push cambios al subtree (si tienes permisos)
git subtree push --prefix=CARPETA URL RAMA

# Ver historial del subtree
git log --grep="git-subtree-dir: CARPETA"
```

## 🎯 **Mejores Prácticas**

1. **📅 Actualizaciones programadas:** Una vez por sprint o release
2. **🧪 Testing:** Siempre probar después de actualizar
3. **📝 Documentación:** Documentar cambios importantes en el commit message
4. **🔄 Backup:** Crear backup antes de actualizaciones importantes
5. **👥 Comunicación:** Avisar al equipo sobre actualizaciones de dependencias

---
