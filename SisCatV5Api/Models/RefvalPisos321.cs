using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefvalPisos321
{
    public int Id { get; set; }

    public int AnnoFiscal { get; set; }

    public double? P8 { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual RefPisos321 IdNavigation { get; set; } = null!;
}
