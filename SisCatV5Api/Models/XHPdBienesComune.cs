using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class XHPdBienesComune
{
    public int AId { get; set; }

    public int? Id { get; set; }

    public int IdPropiedad { get; set; }

    public string? CodigoBcc { get; set; }

    public double? SuperficieCartografica { get; set; }

    public double? SuperficieEdificada { get; set; }

    public int? RefFactorDistribucion { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public string? Action { get; set; }

    public string? Operator { get; set; }

    public DateTime? Actiondate { get; set; }
}
