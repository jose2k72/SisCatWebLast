# 🔄 Script de Actualización - SCN5.ReportsLibrary
# Automatiza la actualización del subtree de reportes desde el repositorio remoto
#
# Uso: .\scripts\update-reports.ps1
# Parámetros opcionales:
#   -RemoteUrl: URL del repositorio remoto (default: GitHub)
#   -Branch: Rama a sincronizar (default: master)
#   -Prefix: Carpeta destino (default: SCN5.ReportsLibrary)
#
# Ejemplo: .\scripts\update-reports.ps1 -Branch "develop"

param(
    [string]$RemoteUrl = "https://github.com/joannacamos/SCN5.ReportsLibrary.git",
    [string]$Branch = "master",
    [string]$Prefix = "SCN5.ReportsLibrary",
    [switch]$DryRun = $false,
    [switch]$Verbose = $false
)

# Configuración de colores para output
$ColorInfo = "Cyan"
$ColorSuccess = "Green"
$ColorWarning = "Yellow"
$ColorError = "Red"

function Write-Step {
    param([string]$Message, [string]$Color = "White")
    Write-Host "🔧 $Message" -ForegroundColor $Color
}

function Write-Success {
    param([string]$Message)
    Write-Host "✅ $Message" -ForegroundColor $ColorSuccess
}

function Write-Warning {
    param([string]$Message)
    Write-Host "⚠️ $Message" -ForegroundColor $ColorWarning
}

function Write-Error-Custom {
    param([string]$Message)
    Write-Host "❌ $Message" -ForegroundColor $ColorError
}

# Header del script
Write-Host ""
Write-Host "🚀 SCN5.ReportsLibrary Updater" -ForegroundColor $ColorInfo
Write-Host "=================================" -ForegroundColor $ColorInfo
Write-Host "📂 Repositorio: $RemoteUrl" -ForegroundColor White
Write-Host "🌿 Rama: $Branch" -ForegroundColor White
Write-Host "📁 Prefijo: $Prefix" -ForegroundColor White
if ($DryRun) {
    Write-Host "🧪 Modo: DRY RUN (solo simulación)" -ForegroundColor $ColorWarning
}
Write-Host ""

# Verificar que estamos en la raíz del repositorio
if (-not (Test-Path ".git")) {
    Write-Error-Custom "No se encontró el directorio .git. Ejecute desde la raíz del repositorio."
    exit 1
}

# Verificar que existe la carpeta del subtree
if (-not (Test-Path $Prefix)) {
    Write-Error-Custom "La carpeta '$Prefix' no existe. ¿Está seguro de que el subtree fue añadido?"
    exit 1
}

# Verificar estado del working tree
Write-Step "Verificando estado del working tree..." $ColorInfo
$gitStatus = git status --porcelain
if ($gitStatus) {
    Write-Warning "Hay cambios sin commitear en el working tree:"
    git status --short
    Write-Host ""
    $response = Read-Host "¿Desea continuar? (y/N)"
    if ($response -ne "y" -and $response -ne "Y") {
        Write-Warning "Operación cancelada por el usuario."
        exit 0
    }
}

# Función para ejecutar comandos Git
function Invoke-GitCommand {
    param([string]$Command, [string]$Description)
    
    Write-Step $Description $ColorInfo
    
    if ($Verbose) {
        Write-Host "💻 Ejecutando: git $Command" -ForegroundColor DarkGray
    }
    
    if ($DryRun) {
        Write-Host "🧪 [DRY RUN] git $Command" -ForegroundColor $ColorWarning
        return $true
    }
    
    try {
        $output = Invoke-Expression "git $Command" 2>&1
        if ($LASTEXITCODE -eq 0) {
            if ($Verbose -and $output) {
                Write-Host $output -ForegroundColor DarkGray
            }
            return $true
        } else {
            Write-Error-Custom "Error ejecutando: git $Command"
            if ($output) {
                Write-Host $output -ForegroundColor $ColorError
            }
            return $false
        }
    }
    catch {
        Write-Error-Custom "Excepción ejecutando: git $Command"
        Write-Host $_.Exception.Message -ForegroundColor $ColorError
        return $false
    }
}

# Backup del estado actual (opcional)
Write-Step "Creando backup del estado actual..." $ColorInfo
$backupBranch = "backup-reports-$(Get-Date -Format 'yyyyMMdd-HHmmss')"
if (-not $DryRun) {
    git branch $backupBranch
    Write-Success "Backup creado en rama: $backupBranch"
} else {
    Write-Host "🧪 [DRY RUN] git branch $backupBranch" -ForegroundColor $ColorWarning
}

# Paso 1: Fetch del remoto
if (-not (Invoke-GitCommand "fetch origin" "Obteniendo cambios del repositorio principal...")) {
    exit 1
}

# Paso 2: Subtree pull
$subtreeCommand = "subtree pull --prefix=$Prefix $RemoteUrl $Branch --squash"
if (-not (Invoke-GitCommand $subtreeCommand "Actualizando subtree desde $RemoteUrl ($Branch)...")) {
    Write-Error-Custom "Error durante la actualización del subtree."
    Write-Warning "Puede restaurar desde la rama de backup: $backupBranch"
    exit 1
}

# Verificación post-actualización
if (-not $DryRun) {
    Write-Step "Verificando integridad post-actualización..." $ColorInfo
    
    # Verificar que la carpeta existe y tiene contenido
    if (Test-Path "$Prefix\NET8\SCN5.Reports\SCN5.Reports.csproj") {
        Write-Success "Estructura del proyecto verificada correctamente."
    } else {
        Write-Warning "Advertencia: No se pudo verificar la estructura esperada del proyecto."
    }
    
    # Mostrar último commit
    Write-Step "Último commit realizado:" $ColorInfo
    git log -1 --oneline
}

# Resumen final
Write-Host ""
Write-Host "🎉 Actualización completada exitosamente!" -ForegroundColor $ColorSuccess
Write-Host ""
Write-Host "📋 Próximos pasos recomendados:" -ForegroundColor $ColorInfo
Write-Host "  1. Verificar que la solución compila correctamente" -ForegroundColor White
Write-Host "  2. Ejecutar tests si los hay" -ForegroundColor White
Write-Host "  3. Realizar commit si todo funciona correctamente" -ForegroundColor White
Write-Host "  4. Eliminar rama de backup si no hay problemas: git branch -d $backupBranch" -ForegroundColor White
Write-Host ""

if ($DryRun) {
    Write-Host "🧪 Este fue un DRY RUN. No se realizaron cambios reales." -ForegroundColor $ColorWarning
    Write-Host "   Para ejecutar realmente, elimine el parámetro -DryRun" -ForegroundColor $ColorWarning
}

Write-Host "✨ Script completado." -ForegroundColor $ColorSuccess
