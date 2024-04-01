using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefvalHuertasPotreros342
{
    public int Id { get; set; }

    public int AnnoFiscal { get; set; }

    public int? Minimo { get; set; }

    public int? Maximo { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual RefHuertasPotreros342 IdNavigation { get; set; } = null!;
}
