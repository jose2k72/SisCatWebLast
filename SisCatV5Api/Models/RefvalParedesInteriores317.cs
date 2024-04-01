using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefvalParedesInteriores317
{
    public int Id { get; set; }

    public int AnnoFiscal { get; set; }

    public double? P4 { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual RefParedesInteriores317 IdNavigation { get; set; } = null!;
}
