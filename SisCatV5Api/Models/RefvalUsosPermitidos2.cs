using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefvalUsosPermitidos2
{
    public int Id { get; set; }

    public int AnnoFiscal { get; set; }

    public double? M1 { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual RefUsosPermitidos2 IdNavigation { get; set; } = null!;
}
