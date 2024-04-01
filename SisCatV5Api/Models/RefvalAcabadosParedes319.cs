using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefvalAcabadosParedes319
{
    public int Id { get; set; }

    public int AnnoFiscal { get; set; }

    public double? P5 { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual RefAcabadosParedes319 IdNavigation { get; set; } = null!;
}
