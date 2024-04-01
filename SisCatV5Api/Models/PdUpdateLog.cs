using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class PdUpdateLog
{
    public int Id { get; set; }

    public string? IdSesion { get; set; }

    public DateTime? Fecha { get; set; }

    public int? IdPropiedad { get; set; }

    public string? Entidad { get; set; }

    public string? Modificacion { get; set; }

    public string? Columnas { get; set; }

    public int? IdOperador { get; set; }

    public bool? Procesado { get; set; }
}
