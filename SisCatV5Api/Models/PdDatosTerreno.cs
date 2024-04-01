using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class PdDatosTerreno
{
    public int IdPropiedad { get; set; }

    public double? SuperficieLegal { get; set; }

    public double? SuperficieCartografica { get; set; }

    public int? RefTipoValoracion { get; set; }

    public int? RefPoligonoValor { get; set; }

    public int? RefGrupoValorUniforme { get; set; }

    public double? Cbudirecto { get; set; }

    public bool? NotificarxLegal { get; set; }

    public bool? CalcularxLegal { get; set; }

    public bool? NotificarxCartografia { get; set; }

    public bool? CalcularxCartografia { get; set; }

    public int? RefForma303 { get; set; }

    public int? RefTopografia304 { get; set; }

    public int? RefNivel306 { get; set; }

    public int? RefDrenaje305 { get; set; }

    public int? RefDisponibilidadAgua337 { get; set; }

    public int? RefRendimiento338 { get; set; }

    public int? RefTecnologia339 { get; set; }

    public double? FrenteCalle { get; set; }

    public double? LongitudFachada { get; set; }

    public double? LongitudFondo { get; set; }

    public double? SuperficieEdificada { get; set; }

    public double? SuperficieCompartidaPh { get; set; }

    public int? MaskCasosEspeciales { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual OprOperadoresAlfanumerico? IdOperadorNavigation { get; set; }

    public virtual PdPropiedade IdPropiedadNavigation { get; set; } = null!;

    public virtual RefDisponibilidadAgua337? RefDisponibilidadAgua337Navigation { get; set; }

    public virtual RefDrenaje305? RefDrenaje3051 { get; set; }

    public virtual RefAccesibilidadTerreno340? RefDrenaje305Navigation { get; set; }

    public virtual RefFormasTerreno303? RefForma303Navigation { get; set; }

    public virtual RefGruposValorUniforme? RefGrupoValorUniformeNavigation { get; set; }

    public virtual RefNivelTerreno306? RefNivel306Navigation { get; set; }

    public virtual RefZonasValor12? RefPoligonoValorNavigation { get; set; }

    public virtual RefAptitudSuelo339? RefTecnologia339Navigation { get; set; }

    public virtual RefTipoValoracion00? RefTipoValoracionNavigation { get; set; }

    public virtual RefTopografia304? RefTopografia304Navigation { get; set; }
}
