using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefvalInfraestructura341
{
    public int Id { get; set; }

    public int AnnoFiscal { get; set; }

    public double? PuntajeS6 { get; set; }

    public double? T6 { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual RefInfraestructura341 IdNavigation { get; set; } = null!;
}
