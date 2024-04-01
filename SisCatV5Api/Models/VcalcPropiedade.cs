using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class VcalcPropiedade
{
    public int Id { get; set; }

    public int? IdPropiedad { get; set; }

    public int? AnnoFiscal { get; set; }

    public int? RefTipoValoracion { get; set; }

    public bool? EsIndemnizacion { get; set; }

    public double? Superficie { get; set; }

    public double? SuperficieEdificada { get; set; }

    public double? SuperficieCalculo { get; set; }

    public double? ValorCatastral { get; set; }

    public double? ValorTerrenoBruto { get; set; }

    public double? ValorTerrenoNeto { get; set; }

    public double? ValorMejoras { get; set; }

    public double? ValorEdificaciones { get; set; }

    public double? ValorMejorasEdificaciones { get; set; }

    public double? ValorCultivos { get; set; }

    public double? ValorMaquinarias { get; set; }

    public double? CbuterrenoAplicado { get; set; }

    public double? FactorDistribucion { get; set; }

    public double? Fact { get; set; }

    public double? LongitudFachada { get; set; }

    public double? FormaTerreno { get; set; }

    public double? LongitudFondo { get; set; }

    public double? TopografiaTerreno { get; set; }

    public double? CantidadFachadas { get; set; }

    public double? NivelCalle { get; set; }

    public double? Edificabilidad { get; set; }

    public double? FactorSuperficie { get; set; }

    public double? FactorCalculado { get; set; }

    public double? FactorVia { get; set; }

    public double? FactorModifTerreno { get; set; }

    public double? K55FactorUso { get; set; }

    public double? Mk11 { get; set; }

    public double? Mk12 { get; set; }

    public double? Mk13 { get; set; }

    public double? ValorBrutoUnitario { get; set; }

    public double? ValorTotalExcl { get; set; }

    public double? ValorTerrenoExcl { get; set; }

    public double? ValorEdifExcl { get; set; }

    public double? ValorMejorasExcl { get; set; }

    public double? ValorMejorasEdifExcl { get; set; }

    public double? ValorMaquinariasExcl { get; set; }

    public double? ValorCultivosPermExcl { get; set; }

    public double? ValorTotalBcc { get; set; }

    public double? ValorBcc { get; set; }

    public double? ValorTerrenoBcc { get; set; }

    public double? ValorEdifBcc { get; set; }

    public double? ValorMejorasBcc { get; set; }

    public double? ValorMejorasEdifBcc { get; set; }

    public double? ValorMaquinariasBcc { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual OprOperadoresAlfanumerico? IdOperadorNavigation { get; set; }

    public virtual PdPropiedade? IdPropiedadNavigation { get; set; }

    public virtual RefTipoValoracion00? RefTipoValoracionNavigation { get; set; }
}
