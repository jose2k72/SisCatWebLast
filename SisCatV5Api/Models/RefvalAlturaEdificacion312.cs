using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefvalAlturaEdificacion312
{
    public int Id { get; set; }

    public int AnnoFiscal { get; set; }

    public double? Factor { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual RefAlturaEdificacion312 IdNavigation { get; set; } = null!;
}
