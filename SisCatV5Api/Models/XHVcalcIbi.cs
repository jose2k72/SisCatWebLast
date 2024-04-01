using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class XHVcalcIbi
{
    public int AId { get; set; }

    public int? Id { get; set; }

    public int? IdPropiedad { get; set; }

    public Guid? IdContribuyente { get; set; }

    public int? AnnoFiscal { get; set; }

    public int? RefTipoValoracion { get; set; }

    public bool? EsIndemnizacion { get; set; }

    public double? ValorCatastral { get; set; }

    public double? BaseImpositiva { get; set; }

    public double? MontoBeneficioCasaHabitacion { get; set; }

    public double? MontoBeneficioJubilado { get; set; }

    public double? PorcientoBeneficioPropiedad { get; set; }

    public double? MontoBeneficioPropiedad { get; set; }

    public double? Ibi { get; set; }

    public string? Observaciones { get; set; }

    public string? ObservacionesAlContribuyente { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public string? Action { get; set; }

    public string? Operator { get; set; }

    public DateTime? Actiondate { get; set; }
}
