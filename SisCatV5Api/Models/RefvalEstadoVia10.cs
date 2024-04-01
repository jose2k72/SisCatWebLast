using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefvalEstadoVia10
{
    public int Id { get; set; }

    public int AnnoFiscal { get; set; }

    public double? L8 { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual RefEstadoVia10 IdNavigation { get; set; } = null!;
}
