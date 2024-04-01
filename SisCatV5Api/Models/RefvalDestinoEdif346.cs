using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefvalDestinoEdif346
{
    public int Id { get; set; }

    public int AnnoFiscal { get; set; }

    public double? Xz { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual RefDestinoEdif326 IdNavigation { get; set; } = null!;
}
