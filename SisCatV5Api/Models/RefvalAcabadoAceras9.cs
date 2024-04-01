using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefvalAcabadoAceras9
{
    public int Id { get; set; }

    public int AnnoFiscal { get; set; }

    public double? L7 { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual RefAcabadoAceras9 IdNavigation { get; set; } = null!;
}
