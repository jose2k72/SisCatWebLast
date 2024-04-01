using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefvalEntrepiso323
{
    public int Id { get; set; }

    public int AnnoFiscal { get; set; }

    public string? Ubicacion { get; set; }

    public double? Factor { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public double? Puntaje { get; set; }

    public virtual RefEntrepiso323 IdNavigation { get; set; } = null!;
}
