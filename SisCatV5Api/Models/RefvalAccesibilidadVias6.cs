using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefvalAccesibilidadVias6
{
    public int Id { get; set; }

    public int AnnoFiscal { get; set; }

    public double? L4 { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual RefAccesibilidadVias6 IdNavigation { get; set; } = null!;
}
