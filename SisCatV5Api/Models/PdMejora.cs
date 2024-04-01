using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class PdMejora
{
    public int Id { get; set; }

    public int? IdPropiedad { get; set; }

    public int? IdBcc { get; set; }

    public int? LtnId { get; set; }

    public Guid? CodigoSisCat { get; set; }

    public int? RefMejora { get; set; }

    public double? Cantidad { get; set; }

    public int? AnnoConstruccion { get; set; }

    public int? RefCalidad { get; set; }

    public double? VidaUtil { get; set; }

    public string? Observaciones { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public int? IdValuador { get; set; }

    public DateTime? FechaValuacion { get; set; }

    public virtual PdBienesComune? IdBccNavigation { get; set; }

    public virtual OprOperadoresAlfanumerico? IdOperadorNavigation { get; set; }

    public virtual PdPropiedade? IdPropiedadNavigation { get; set; }

    public virtual OprValuadore? IdValuadorNavigation { get; set; }

    public virtual RefCalidadConstruccion314? RefCalidadNavigation { get; set; }

    public virtual RefMejorasTerreno308? RefMejoraNavigation { get; set; }
}
