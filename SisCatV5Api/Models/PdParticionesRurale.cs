using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class PdParticionesRurale
{
    public int Id { get; set; }

    public int IdPropiedad { get; set; }

    public int? Numero { get; set; }

    public int? RefTipoHuertasPotreros342 { get; set; }

    public double? Superficie { get; set; }

    public int? RefCodigoZv308 { get; set; }

    public int? RefGruposValoriforme { get; set; }

    public double? Cbudirecto { get; set; }

    public int? RefTopografia304 { get; set; }

    public int? RefDisponibilidadAgua337 { get; set; }

    public int? RefRendimiento338 { get; set; }

    public int? RefTecnologia339 { get; set; }

    public int? RefAccesibilidad340 { get; set; }

    public int? RefInfraestructura341 { get; set; }

    public int? LtnId { get; set; }

    public string? Observaciones { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public int? IdValuador { get; set; }

    public DateTime? FechaValuacion { get; set; }

    public int? IdDelineador { get; set; }

    public DateTime? FechaDelineacion { get; set; }

    public int? IdOperadorGrafico { get; set; }

    public DateTime? FechaGrafico { get; set; }

    public virtual PdPropiedade IdPropiedadNavigation { get; set; } = null!;

    public virtual RefAccesibilidadTerreno340? RefAccesibilidad340Navigation { get; set; }

    public virtual RefZonasValor12? RefCodigoZv308Navigation { get; set; }

    public virtual RefDisponibilidadAgua337? RefDisponibilidadAgua337Navigation { get; set; }

    public virtual RefGruposValorUniforme? RefGruposValoriformeNavigation { get; set; }

    public virtual RefInfraestructura341? RefInfraestructura341Navigation { get; set; }

    public virtual RefAptitudSuelo339? RefTecnologia339Navigation { get; set; }

    public virtual RefHuertasPotreros342? RefTipoHuertasPotreros342Navigation { get; set; }

    public virtual RefTopografia304? RefTopografia304Navigation { get; set; }
}
