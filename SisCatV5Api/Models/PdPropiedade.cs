using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class PdPropiedade
{
    public int Id { get; set; }

    public int? Distrito { get; set; }

    public int? IdBarrio { get; set; }

    public int? IdManzana { get; set; }

    public int? RefEstado { get; set; }

    public string? CodigoSisCat { get; set; }

    public string? CodigoSisCatScn4 { get; set; }

    public int? AnnoFiscal { get; set; }

    public string? NombrePopularRazonComercial { get; set; }

    public Guid? IdContribuyente { get; set; }

    public string? SujetoPasivoDescripcion { get; set; }

    public string? PropietarioDescripcion { get; set; }

    public byte? RegimenPh { get; set; }

    public int? IdPropiedadMatriz { get; set; }

    public int? IdEdificacionMatriz { get; set; }

    public string? Mpineter { get; set; }

    public bool? Catastrado { get; set; }

    public string? Ncineter { get; set; }

    public string? Nap { get; set; }

    public int? LtnId { get; set; }

    public string? DireccionComun { get; set; }

    public string? DireccionNormalizada { get; set; }

    public string? Local { get; set; }

    public string? Modulo { get; set; }

    public string? Planta { get; set; }

    public string? Vivienda { get; set; }

    public string? Bloque { get; set; }

    public string? ManzanaUrbanizador { get; set; }

    public string? LocalizacionGoogleMaps { get; set; }

    public int? RefOrigenAvaluo { get; set; }

    public int? RefConceptoAvaluo { get; set; }

    public int? RefUsoPredominante { get; set; }

    public bool? EsUrbano { get; set; }

    public byte? EsComercial { get; set; }

    public byte? EsResidencial { get; set; }

    public byte? EsIndemnizacion { get; set; }

    public byte? EsTramite { get; set; }

    public string? NumTramite { get; set; }

    public int? MaskCasosEspeciales { get; set; }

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

    public virtual ICollection<EdEdificacione> EdEdificaciones { get; set; } = new List<EdEdificacione>();

    public virtual ICollection<EdMejora> EdMejoras { get; set; } = new List<EdMejora>();

    public virtual EdEdificacione? IdEdificacionMatrizNavigation { get; set; }

    public virtual PdPropiedade? IdPropiedadMatrizNavigation { get; set; }

    public virtual ICollection<PdPropiedade> InverseIdPropiedadMatrizNavigation { get; set; } = new List<PdPropiedade>();

    public virtual ICollection<LnkPhBcc> LnkPhBccs { get; set; } = new List<LnkPhBcc>();

    public virtual ICollection<LnkPropiedadesColindancia> LnkPropiedadesColindancia { get; set; } = new List<LnkPropiedadesColindancia>();

    public virtual ICollection<LnkPropiedadesPropietario> LnkPropiedadesPropietarios { get; set; } = new List<LnkPropiedadesPropietario>();

    public virtual ICollection<PdBienesComune> PdBienesComunes { get; set; } = new List<PdBienesComune>();

    public virtual PdDatosTerreno? PdDatosTerreno { get; set; }

    public virtual ICollection<PdExencionesTributaria> PdExencionesTributaria { get; set; } = new List<PdExencionesTributaria>();

    public virtual ICollection<PdHistorium> PdHistoria { get; set; } = new List<PdHistorium>();

    public virtual ICollection<PdHistoriaDetalle> PdHistoriaDetalles { get; set; } = new List<PdHistoriaDetalle>();

    public virtual ICollection<PdMaquinaria> PdMaquinaria { get; set; } = new List<PdMaquinaria>();

    public virtual ICollection<PdMejora> PdMejoras { get; set; } = new List<PdMejora>();

    public virtual ICollection<PdParticionesRurale> PdParticionesRurales { get; set; } = new List<PdParticionesRurale>();

    public virtual ICollection<VcalcIbi> VcalcIbis { get; set; } = new List<VcalcIbi>();

    public virtual ICollection<VcalcPropiedade> VcalcPropiedades { get; set; } = new List<VcalcPropiedade>();
}
