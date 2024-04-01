using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class VSuamCertificadosInscritosIneter
{
    public int PkRegistro { get; set; }

    public Guid? IdLote { get; set; }

    public string? UserUpload { get; set; }

    public DateTime? FechaUpload { get; set; }

    public int? No { get; set; }

    public string? NumeroTransaccion { get; set; }

    public string? NumeroCertificado { get; set; }

    public DateTime? FechaEmision { get; set; }

    public string? ObjTramite { get; set; }

    public string? Municipio { get; set; }

    public string? NcMatriz { get; set; }

    public string? MapaParcelaMatriz { get; set; }

    public decimal? AreaMatriz { get; set; }

    public string? DireccionMatriz { get; set; }

    public string? NcNueva { get; set; }

    public string? MapaParcelaNueva { get; set; }

    public decimal? AreaNueva { get; set; }

    public string? DireccionNueva { get; set; }

    public string? Enajenante { get; set; }

    public string? IdentificacionE { get; set; }

    public string? TipoIdentificacionE { get; set; }

    public string? Drfinca { get; set; }

    public string? Drnap { get; set; }

    public string? Drasiento { get; set; }

    public string? Adquirente { get; set; }

    public string? IdentificacionA { get; set; }

    public string? TipoIdentificacionA { get; set; }

    public string? Nota { get; set; }

    public string? Finca { get; set; }

    public string? Tomo { get; set; }

    public string? Folio { get; set; }

    public string? Asiento { get; set; }

    public string? Nap { get; set; }

    public DateTime? FechaActualizacionCf { get; set; }

    public string? TipoCertificado { get; set; }

    public string? ObservacionAlma { get; set; }

    public Guid? TipoActualizacionAlma { get; set; }

    public int? CatAnalisisAlma { get; set; }

    public bool? ActualizarAlma { get; set; }

    public bool? ActualizadoAlma { get; set; }

    public string? UserRevisa { get; set; }

    public DateTime? FechaActualizacionAlma { get; set; }
}
