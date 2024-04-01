using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class XHMzBarrio
{
    public int AId { get; set; }

    public int? Id { get; set; }

    public string? NombreAbreviado { get; set; }

    public string? Nombre { get; set; }

    public int? LtnId { get; set; }

    public int? RefTipoBarrio { get; set; }

    public double? Superficie { get; set; }

    public int? Poblacion { get; set; }

    public string? Observaciones { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public int? IdOperadorGrafico { get; set; }

    public DateTime? FechaGrafico { get; set; }

    public string? Action { get; set; }

    public string? Operator { get; set; }

    public DateTime? Actiondate { get; set; }
}
