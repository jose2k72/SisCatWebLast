using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefvalSanitarios325
{
    public int Id { get; set; }

    public int AnnoFiscal { get; set; }

    public double? P10 { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual RefSanitarios325 IdNavigation { get; set; } = null!;
}
