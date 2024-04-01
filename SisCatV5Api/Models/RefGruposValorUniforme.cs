using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefGruposValorUniforme
{
    public int Id { get; set; }

    public int? AnnoFiscal { get; set; }

    public string? Nombre { get; set; }

    public double? Min { get; set; }

    public double? Max { get; set; }

    public double? Cbu { get; set; }

    public double? Cbubv { get; set; }

    public double? Cbumv { get; set; }

    public double? Cbuav { get; set; }

    public virtual ICollection<PdDatosTerreno> PdDatosTerrenos { get; set; } = new List<PdDatosTerreno>();

    public virtual ICollection<PdParticionesRurale> PdParticionesRurales { get; set; } = new List<PdParticionesRurale>();
}
