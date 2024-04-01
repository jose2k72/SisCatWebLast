using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class XHLnkPhBcc
{
    public int AId { get; set; }

    public int? Id { get; set; }

    public int? IdPh { get; set; }

    public int? IdBcc { get; set; }

    public double? PorCiento { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public string? Action { get; set; }

    public string? Operator { get; set; }

    public DateTime? Actiondate { get; set; }
}
