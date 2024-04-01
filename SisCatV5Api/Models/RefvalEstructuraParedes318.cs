using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefvalEstructuraParedes318
{
    public int Id { get; set; }

    public int AnnoFiscal { get; set; }

    public double? Puntaje { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual RefEstructuraParedes318 IdNavigation { get; set; } = null!;
}
