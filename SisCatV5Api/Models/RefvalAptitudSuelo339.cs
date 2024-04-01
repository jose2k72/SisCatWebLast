using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefvalAptitudSuelo339
{
    public int Id { get; set; }

    public int AnnoFiscal { get; set; }

    public double? R3 { get; set; }

    public double? PuntajeS3 { get; set; }

    public double? T3 { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual RefAptitudSuelo339 IdNavigation { get; set; } = null!;
}
