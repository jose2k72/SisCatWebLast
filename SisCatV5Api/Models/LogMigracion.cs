using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class LogMigracion
{
    public string? CodigoSiscat { get; set; }

    public int? AnnoFiscal { get; set; }

    public string? Mensaje { get; set; }

    public DateTime? Fecha { get; set; }
}
