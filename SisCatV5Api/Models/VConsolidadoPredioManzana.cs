using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class VConsolidadoPredioManzana
{
    public int Id { get; set; }

    public int? IdManzana { get; set; }

    public string? CodigoManzana { get; set; }

    public string? CodigoSisCat { get; set; }

    public string? Mpineter { get; set; }

    public bool? Catastrado { get; set; }

    public string? Ncineter { get; set; }

    public string? Nap { get; set; }

    public string? DireccionComun { get; set; }

    public int? RefOrigenAvaluo { get; set; }

    public string? Procedencia { get; set; }

    public string? NombreContribuyente { get; set; }

    public double? ValorCatastral { get; set; }

    public string? MontoExencion { get; set; }

    public double? Ibi { get; set; }

    public double? Ibipotencial { get; set; }

    public int? AnnoFiscal { get; set; }

    public double? Superficie { get; set; }

    public double? SuperficieEdificada { get; set; }
}
