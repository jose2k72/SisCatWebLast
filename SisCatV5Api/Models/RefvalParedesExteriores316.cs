using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefvalParedesExteriores316
{
    public int Id { get; set; }

    public int AnnoFiscal { get; set; }

    public double? P3 { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual RefParedesExteriores316 IdNavigation { get; set; } = null!;
}
