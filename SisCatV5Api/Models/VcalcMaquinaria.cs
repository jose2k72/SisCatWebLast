using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class VcalcMaquinaria
{
    public int Id { get; set; }

    public int? IdMaquinaria { get; set; }

    public int? AnnoFiscal { get; set; }

    public double? Costo { get; set; }

    public double? VidaUtil { get; set; }

    public double? ValorBruto { get; set; }

    public double? ValorNeto { get; set; }

    public double? Factor7 { get; set; }

    public double? XedoConser { get; set; }

    public bool? EsCalculado { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public int? IdValuador { get; set; }

    public DateTime? FechaValuacion { get; set; }
}
