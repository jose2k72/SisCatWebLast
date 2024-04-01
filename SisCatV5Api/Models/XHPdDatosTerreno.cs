using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class XHPdDatosTerreno
{
    public int AId { get; set; }

    public int IdPropiedad { get; set; }

    public int? RefForma303 { get; set; }

    public int? RefTopografia304 { get; set; }

    public int? RefNivel306 { get; set; }

    public int? RefDrenaje305 { get; set; }

    public int? RefDisponibilidadAgua337 { get; set; }

    public int? RefRendimiento338 { get; set; }

    public int? RefTecnologia339 { get; set; }

    public double? SuperficieLegal { get; set; }

    public double? SuperficieCartografica { get; set; }

    public double? FrenteCalle { get; set; }

    public double? LongitudFachada { get; set; }

    public double? LongitudFondo { get; set; }

    public double? SuperficieEdificada { get; set; }

    public double? SuperficieCompartidaPh { get; set; }

    public int? RefTipoValoracion { get; set; }

    public bool? NotificarxLegal { get; set; }

    public bool? CalcularxLegal { get; set; }

    public bool? NotificarxCartografia { get; set; }

    public bool? CalcularxCartografia { get; set; }

    public int? RefPoligonoValor { get; set; }

    public int? RefGrupoValorUniforme { get; set; }

    public double? Cbudirecto { get; set; }

    public int? Mask { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }
}
