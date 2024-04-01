using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefvalRevestimientoVias8
{
    public int Id { get; set; }

    public int AnnoFiscal { get; set; }

    public double? L6 { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual RefRevestimientoVias8 IdNavigation { get; set; } = null!;
}
