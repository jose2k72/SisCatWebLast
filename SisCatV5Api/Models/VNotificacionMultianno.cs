using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class VNotificacionMultianno
{
    public int Id { get; set; }

    public string? CodigoSisCat { get; set; }

    public string? CodigoIneter { get; set; }

    public bool? Catastrado { get; set; }

    public string? Nap { get; set; }

    public string? Ncineter { get; set; }

    public string IdMarcaAgua { get; set; } = null!;

    public string? NombrePopular { get; set; }

    public string? DireccionComun { get; set; }

    public int? RefUsoPredominante { get; set; }

    public string? UsoPredominante { get; set; }

    public int? RefOrigenAvaluo { get; set; }

    public string? Procedencia { get; set; }

    public string? ObservacionesAlContribuyente { get; set; }

    public string? Finca { get; set; }

    public string? Tomo { get; set; }

    public string? Folio { get; set; }

    public string? Asiento { get; set; }

    public string? Pnap { get; set; }

    public DateTime? Fechadquisicion { get; set; }

    public DateTime? FechaInscripciOn { get; set; }

    public Guid? IdContribuyente { get; set; }

    public string? NombrePropietario { get; set; }

    public string? NombreContribuyente { get; set; }

    public string CedulaContrib { get; set; } = null!;

    public string RucContrib { get; set; } = null!;

    public string CedulaPropiet { get; set; } = null!;

    public string RucPropiet { get; set; } = null!;

    public string? NombreApoderado { get; set; }

    public string? CedulaApoderado { get; set; }

    public string? DomicilioFiscal { get; set; }

    public string TelefonosContrib { get; set; } = null!;

    public string TelefonosPropiet { get; set; } = null!;

    public int? AnnoFiscal { get; set; }

    public double? ValorCatastral { get; set; }

    public double? BaseImpositiva { get; set; }

    public double? MontoBeneficioCasaHabitacion { get; set; }

    public double? MontoBeneficioJubilado { get; set; }

    public double? PorcientoBeneficioPropiedad { get; set; }

    public double? MontoBeneficioPropiedad { get; set; }

    public double? Ibi { get; set; }

    public double? ValorTerrenoNeto { get; set; }

    public double? ValorMejoras { get; set; }

    public double? ValorEdificaciones { get; set; }

    public double? ValorMejorasEdificaciones { get; set; }

    public double? ValorCultivos { get; set; }

    public double? ValorMaquinarias { get; set; }

    public double? Superficie { get; set; }

    public double? SuperficieEdificada { get; set; }

    public int? AnnoFiscal1 { get; set; }

    public double? ValorCatastral1 { get; set; }

    public double? BaseImpositiva1 { get; set; }

    public double? MontoBeneficioCasaHabitacion1 { get; set; }

    public double? MontoBeneficioJubilado1 { get; set; }

    public double? PorcientoBeneficioPropiedad1 { get; set; }

    public double? MontoBeneficioPropiedad1 { get; set; }

    public double? Ibi1 { get; set; }

    public double? ValorNeto1 { get; set; }

    public double? ValorMejoras1 { get; set; }

    public double? ValorEdificaciones1 { get; set; }

    public double? ValorMejorasEdifciaciones1 { get; set; }

    public double? ValorCultivos1 { get; set; }

    public double? ValorMaquinarias1 { get; set; }

    public double? Superficie1 { get; set; }

    public double? SuperficieEdificada1 { get; set; }

    public int? AnnoFiscal2 { get; set; }

    public double? ValorCatastral2 { get; set; }

    public double? BaseImpositiva2 { get; set; }

    public double? MontoBeneficioCasaHabitacion2 { get; set; }

    public double? MontoBeneficioJubilado2 { get; set; }

    public double? PorcientoBeneficioPropiedad2 { get; set; }

    public double? MontoBeneficioPropiedad2 { get; set; }

    public double? Ibi2 { get; set; }

    public double? ValorNeto2 { get; set; }

    public double? ValorMejoras2 { get; set; }

    public double? ValorEdificaciones2 { get; set; }

    public double? ValorMejorasEdifciaciones2 { get; set; }

    public double? ValorCultivos2 { get; set; }

    public double? ValorMaquinarias2 { get; set; }

    public double? Superficie2 { get; set; }

    public double? SuperficieEdificada2 { get; set; }

    public string? Exenciones { get; set; }

    public string? Exenciones1 { get; set; }

    public string? Exenciones2 { get; set; }

    public string? ObservacionesInternas { get; set; }

    public string? ObservacionesInternas1 { get; set; }

    public string? ObservacionesInternas2 { get; set; }

    public string? CodigoSisCatScn4 { get; set; }

    public string? TipoValoracion { get; set; }

    public string? TipoValoracion1 { get; set; }

    public string? TipoValoracion2 { get; set; }

    public byte? EsIndemnizacion { get; set; }
}
