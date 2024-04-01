using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class VrMejorasterreno
{
    public int? IdPropiedad { get; set; }

    public int IdMejora { get; set; }

    public int? RefMejora { get; set; }

    public string Sigmejora { get; set; } = null!;

    public string? Mejora { get; set; }

    public double? Cantidad { get; set; }

    public int? AnnoConstruccion { get; set; }

    public double? VidaUtil { get; set; }

    public int? RefCalidad { get; set; }

    public string? Sigcalidad { get; set; }

    public double? Valor { get; set; }
}
