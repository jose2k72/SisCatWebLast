using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class XHPdPropiedade
{
    public int AId { get; set; }

    public int? Id { get; set; }

    public int? RefEstado { get; set; }

    public string? CodigoSisCat { get; set; }

    public int Distrito { get; set; }

    public int? AnnoFiscal { get; set; }

    public string? NombrePopularRazonComercial { get; set; }

    public Guid? IdContribuyente { get; set; }

    public string? SujetoPasivoDescripcion { get; set; }

    public string? PropietarioDescripcion { get; set; }

    public int? IdBarrio { get; set; }

    public int? IdManzana { get; set; }

    public byte? RegimenPh { get; set; }

    public int? IdPropiedadMatriz { get; set; }

    public int? IdEdificacionMatriz { get; set; }

    public string? Mpineter { get; set; }

    public bool? Catastrado { get; set; }

    public string? Ncineter { get; set; }

    public string? Nap { get; set; }

    public int? LtnId { get; set; }

    public int? IdCcineter { get; set; }

    public string? DireccionComun { get; set; }

    public string? DireccionNormalizada { get; set; }

    public string? LocalizacionGoogleMaps { get; set; }

    public string? Local { get; set; }

    public string? Modulo { get; set; }

    public string? Planta { get; set; }

    public string? Vivienda { get; set; }

    public string? Bloque { get; set; }

    public string? ManzanaUrbanizador { get; set; }

    public int? RefOrigenAvaluo { get; set; }

    public int? RefConceptoAvaluo { get; set; }

    public int? RefUsoPredominante { get; set; }

    public bool? EsUrbano { get; set; }

    public int? MaskCasosEspeciales { get; set; }

    public byte? EsComercial { get; set; }

    public byte? EsResidencial { get; set; }

    public byte? EsIndemnizada { get; set; }

    public string? ObservacionesAlContribuyente { get; set; }

    public string? ObservacionesInternas { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public int? IdOperadorGrafico { get; set; }

    public DateTime? FechaGrafico { get; set; }

    public int? IdValuador { get; set; }

    public DateTime? FechaValuacion { get; set; }

    public int? IdDelineador { get; set; }

    public DateTime? FechaDelineacion { get; set; }

    public string? Action { get; set; }

    public string? Operator { get; set; }

    public DateTime? Actiondate { get; set; }
}
