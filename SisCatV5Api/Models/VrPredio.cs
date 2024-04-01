using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class VrPredio
{
    public int Idpredio { get; set; }

    public string? Codigosiscat { get; set; }

    public int? IdBarrio { get; set; }

    public string? CodMatriz { get; set; }

    public byte? RegimenPh { get; set; }

    public string? Mpineter { get; set; }

    public bool? Catastrado { get; set; }

    public string? Ncineter { get; set; }

    public string? Nap { get; set; }

    public int? RefOrigenAvaluo { get; set; }

    public string? DescOrigenAvaluo { get; set; }

    public string? DireccionComun { get; set; }

    public int? RefUsoPredominante { get; set; }

    public string? Usopredominante { get; set; }

    public int? RefForma303 { get; set; }

    public string? Sigforma { get; set; }

    public string? Operadores { get; set; }

    public int? RefTopografia304 { get; set; }

    public string? Sigtopografia { get; set; }

    public int? RefNivel306 { get; set; }

    public string? Signivel { get; set; }

    public string? Zonavalor { get; set; }

    public int? RefDrenaje305 { get; set; }

    public string? Sigdrenaje { get; set; }

    public double? FrenteCalle { get; set; }

    public double? LongitudFachada { get; set; }

    public double? LongitudFondo { get; set; }

    public double? SuperficieLegal { get; set; }

    public bool? NotificarxLegal { get; set; }

    public bool? CalcularxLegal { get; set; }

    public double? SuperficieCartografica { get; set; }

    public bool? NotificarxCartografia { get; set; }

    public bool? CalcularxCartografia { get; set; }

    public double? SuperficieEdificada { get; set; }

    public Guid? IdContribuyente { get; set; }

    public string? Contribuyente { get; set; }

    public DateTime? Fechadquisicion { get; set; }

    public string? Finca { get; set; }

    public string? Tomo { get; set; }

    public string? Folio { get; set; }

    public string? Asiento { get; set; }

    public DateTime? FechaInscripciOn { get; set; }

    public string? Pnap { get; set; }

    public double FactorModifTerreno { get; set; }

    public double FactorVia { get; set; }

    public string? Sigdispagua { get; set; }

    public string? Sigrend { get; set; }

    public string? Sigtecn { get; set; }

    public double? ValorTerrenoNeto { get; set; }

    public string? TipoValoracion { get; set; }

    public string? ObservacionesInternas { get; set; }

    public string? Exencion { get; set; }

    public double ValorBruto { get; set; }

    public int? AnnoFiscal { get; set; }

    public byte? EsIndemnizacion { get; set; }

    public string? NumTramite { get; set; }
}
