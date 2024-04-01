using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class XHOprOperadoresAlfanumerico
{
    public int AId { get; set; }

    public int? Id { get; set; }

    public string? Siglas { get; set; }

    public string? Nombre { get; set; }

    public string? WindowsUserName { get; set; }

    public byte[]? Password { get; set; }

    public byte[]? Permisos { get; set; }

    public string? WindowsUserKey { get; set; }

    public int? DefAnnoFiscal { get; set; }

    public string? AlfaConnectionString { get; set; }

    public byte? Activo { get; set; }

    public DateTime? FechaAlta { get; set; }

    public DateTime? FechaBaja { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public string? Action { get; set; }

    public string? Operator { get; set; }

    public DateTime? Actiondate { get; set; }
}
