using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class VrMejorasedif
{
    public int? IdEdificacion { get; set; }

    public int? RefMejora { get; set; }

    public string Sigmejora { get; set; } = null!;

    public string? Mejora { get; set; }

    public double? Cantidad { get; set; }

    public int? AnnoConstruccion { get; set; }

    public int? RefCalidad314 { get; set; }

    public string? Sigcalidad { get; set; }
}
