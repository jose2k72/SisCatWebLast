using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class XHMzManzana
{
    public int AId { get; set; }

    public int? Id { get; set; }

    public string? CodigoSisCat { get; set; }

    public int? IdBarrio { get; set; }

    public int? LtnId { get; set; }

    public double? AreaMinima { get; set; }

    public double? FactorOcupacionTotal { get; set; }

    public double? FactorOcupacionSuelo { get; set; }

    public string? Observaciones { get; set; }

    public int? IdDelineador { get; set; }

    public DateTime? FechaDelineado { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public int? IdOperadorGrafico { get; set; }

    public DateTime? FechaGrafico { get; set; }

    public string? Action { get; set; }

    public string? Operator { get; set; }

    public DateTime? Actiondate { get; set; }
}
