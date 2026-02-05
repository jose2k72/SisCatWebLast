using Microsoft.AspNetCore.Mvc;
using Entities.NonPersistentTypes;
using Services;
using static Entities.NonPersistentTypes.myTypes;
using Contracts;

namespace SisCatV5Api.Controllers
{
    /// <summary>
    /// Controlador temporal para autenticación (solución solicitada por el jefe)
    /// </summary>
    [ApiController]
    [Route("[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly Serilog.ILogger _logger;
        private readonly IConfigurationService _configService;

        public AuthController(Serilog.ILogger logger, IConfigurationService configService)
        {
            _logger = logger;
            _configService = configService;
        }

        /// <summary>
        /// Login temporal - SOLO acepta admin/admin y retorna configuración con año fiscal actual
        /// </summary>
        /// <param name="loginRequest">Credenciales de login</param>
        /// <returns>Configuración de usuario autenticado con año fiscal actual</returns>
        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
        {
            try
            {
                // CORRECCIÓN: Solo permitir admin/admin (según requerimiento)
                if (string.IsNullOrEmpty(loginRequest.Username) ||
                    string.IsNullOrEmpty(loginRequest.Password) ||
                    loginRequest.Username.ToLower() != "admin" ||
                    loginRequest.Password != "admin")
                {
                    return Unauthorized(new { success = false, message = "Credenciales inválidas" });
                }

                await Task.Delay(100); // Simular delay de autenticación

                // CORRECCIÓN: Obtener configuración real con año fiscal desde BD
                var config = await _configService.GetConfigurationAsync();
                if (config == null)
                {
                    return StatusCode(500, new { success = false, message = "Error obteniendo configuración del sistema" });
                }

                // Configurar usuario como Admin con la configuración real
                GlobalUserContext.SetUserContext("admin", SisCatPermisos.Admin, config.annoFiscal ?? DateTime.Now.Year);

                return Ok(new
                {
                    userName = config.userName,
                    userPermissions = (int)config.userPermissions,
                    isAuthenticated = config.isAuthenticated,
                    annoFiscal = config.annoFiscal, // CORRECCIÓN: Año fiscal desde BD
                    dbVersion = config.dbVersion,
                    webVersion = config.webVersion,
                    success = true
                });
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error en login temporal");
                return StatusCode(500, new { success = false, message = "Error interno del servidor" });
            }
        }

        /// <summary>
        /// Obtiene la configuración actual del usuario con año fiscal actualizado
        /// </summary>
        /// <returns>Configuración del usuario actual</returns>
        [HttpGet]
        [Route("config")]
        public async Task<IActionResult> GetConfig()
        {
            try
            {
                // CORRECCIÓN: Obtener configuración actualizada desde BD
                var config = await _configService.GetConfigurationAsync();
                if (config == null)
                {
                    // Fallback a configuración local si hay problemas con BD
                    config = GlobalUserContext.GetCurrentConfig();
                }

                return Ok(config);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error obteniendo configuración");
                // Fallback a configuración local
                var localConfig = GlobalUserContext.GetCurrentConfig();
                return Ok(localConfig);
            }
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            // En el futuro aquí irá la lógica de logout real
            GlobalUserContext.ClearUserContext();
            return Ok(new { Success = true, Message = "Logout exitoso" });
        }

        [HttpGet("current-user")]
        public async Task<IActionResult> GetCurrentUser()
        {
            try
            {
                // CORRECCIÓN: Usar configuración actualizada
                var config = await _configService.GetConfigurationAsync();
                if (config == null)
                {
                    config = GlobalUserContext.GetCurrentConfig();
                }

                return Ok(new
                {
                    UserName = config.userName,
                    Permissions = (int)config.userPermissions,
                    IsAuthenticated = config.isAuthenticated,
                    AnnoFiscal = config.annoFiscal // CORRECCIÓN: Año fiscal actual
                });
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error obteniendo usuario actual");
                var localConfig = GlobalUserContext.GetCurrentConfig();
                return Ok(new
                {
                    UserName = localConfig.userName,
                    Permissions = (int)localConfig.userPermissions,
                    IsAuthenticated = localConfig.isAuthenticated,
                    AnnoFiscal = localConfig.annoFiscal
                });
            }
        }
    }

    /// <summary>
    /// Clase para recibir credenciales de login
    /// </summary>
    public class LoginRequest
    {
        public string? Username { get; set; }
        public string? Password { get; set; }
    }

    public class LoginResponse
    {
        public bool Success { get; set; }
        public string? UserName { get; set; }
        public int Permissions { get; set; }
        public int? AnnoFiscal { get; set; }
        public string? Message { get; set; }
    }
}