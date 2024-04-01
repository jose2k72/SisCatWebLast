using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class VrViascolindante
{
    public int? IdPredio { get; set; }

    public double? LongitudFrente { get; set; }

    public int? Porciento { get; set; }

    public int? RefRevestimientoCalzada { get; set; }

    public string? Sigrevestimiento { get; set; }

    public byte? AccesoPrincipal { get; set; }

    public string? CodVia { get; set; }

    public string? ZonaValor { get; set; }

    public int? IdVia { get; set; }
}
