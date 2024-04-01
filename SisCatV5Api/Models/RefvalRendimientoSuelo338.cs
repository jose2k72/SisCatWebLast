using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefvalRendimientoSuelo338
{
    public int Id { get; set; }

    public int AnnoFiscal { get; set; }

    public double? R2 { get; set; }

    public double? PuntajeS2 { get; set; }

    public double? T2 { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual RefRendimientoSuelo338 IdNavigation { get; set; } = null!;
}
