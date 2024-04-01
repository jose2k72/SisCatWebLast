using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefvalAccesibilidadTerreno
{
    public int Id { get; set; }

    public int AnnoFiscal { get; set; }

    public double? PuntajeS5 { get; set; }

    public double? T5 { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual RefAccesibilidadTerreno340 IdNavigation { get; set; } = null!;
}
