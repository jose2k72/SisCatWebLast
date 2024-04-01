using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefvalPuertasVentanas324
{
    public int Id { get; set; }

    public int AnnoFiscal { get; set; }

    public double? P9 { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual RefPuertasVentanas324 IdNavigation { get; set; } = null!;
}
