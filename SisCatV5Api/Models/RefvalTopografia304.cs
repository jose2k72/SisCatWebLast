using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefvalTopografia304
{
    public int Id { get; set; }

    public int AnnoFiscal { get; set; }

    public double? K4 { get; set; }

    public double? PuntajeS4 { get; set; }

    public double? T4 { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual RefTopografia304 IdNavigation { get; set; } = null!;
}
