using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefvalDisponibilidadAgua337
{
    public int Id { get; set; }

    public int AnnoFiscal { get; set; }

    public double? R1 { get; set; }

    public double? PuntajeS1 { get; set; }

    public double? T1 { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual RefDisponibilidadAgua337 IdNavigation { get; set; } = null!;
}
