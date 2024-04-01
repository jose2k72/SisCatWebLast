using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class VcalcEdificacionesMejora
{
    public int Id { get; set; }

    public int? IdMejora { get; set; }

    public int? IdEdificacion { get; set; }

    public int? AnnoFiscal { get; set; }

    public double? VidaUtil { get; set; }

    public double? Valor { get; set; }

    public bool? EsCalculado { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }
}
