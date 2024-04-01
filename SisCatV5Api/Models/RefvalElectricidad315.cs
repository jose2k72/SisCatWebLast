using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefvalElectricidad315
{
    public int Id { get; set; }

    public int AnnoFiscal { get; set; }

    public double? P2 { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual RefElectricidad315 IdNavigation { get; set; } = null!;
}
