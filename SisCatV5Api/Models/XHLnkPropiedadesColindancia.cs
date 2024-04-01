using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class XHLnkPropiedadesColindancia
{
    public int AId { get; set; }

    public int? Id { get; set; }

    public int? IdPropiedad { get; set; }

    public int? IdVia { get; set; }

    public double? LongitudFrente { get; set; }

    public int? Porciento { get; set; }

    public int? RefRevestimientoCalzada { get; set; }

    public byte? AccesoPrincipal { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public string? Action { get; set; }

    public string? Operator { get; set; }

    public DateTime? Actiondate { get; set; }
}
