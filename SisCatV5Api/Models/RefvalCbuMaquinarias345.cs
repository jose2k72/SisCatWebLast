using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefvalCbuMaquinarias345
{
    public int Id { get; set; }

    public int AnnoFiscal { get; set; }

    public double? Valor { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual RefCbuMaquinarias345 IdNavigation { get; set; } = null!;
}
