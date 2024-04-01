using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefvalCieloRaso313
{
    public int Id { get; set; }

    public int AnnoFiscal { get; set; }

    public double? P1 { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual RefCieloRaso313 IdNavigation { get; set; } = null!;
}
