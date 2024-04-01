using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefvalCubiertaTechos322
{
    public int Id { get; set; }

    public int AnnoFiscal { get; set; }

    public double? LaminaAcero { get; set; }

    public double? LaminaMadera { get; set; }

    public double? P6Deprecated { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual RefCubiertaTechos322 IdNavigation { get; set; } = null!;
}
