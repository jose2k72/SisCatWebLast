using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class XHPdMejora
{
    public int AId { get; set; }

    public int? Id { get; set; }

    public int? IdPropiedad { get; set; }

    public int? IdBcc { get; set; }

    public Guid? CodigoSisCat { get; set; }

    public int? RefMejora { get; set; }

    public double? Cantidad { get; set; }

    public int? AnnoConstruccion { get; set; }

    public int? RefCalidad { get; set; }

    public double? VidaUtil { get; set; }

    public string? Observaciones { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public int? IdValuador { get; set; }

    public DateTime? FechaValuacion { get; set; }
}
