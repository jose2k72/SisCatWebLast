using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefvalEstructuraTecho320
{
    public int Id { get; set; }

    public int AnnoFiscal { get; set; }

    public string? EstructuraLamina { get; set; }

    public double? Factor { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual RefEstructuraTecho320 IdNavigation { get; set; } = null!;
}
