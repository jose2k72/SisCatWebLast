using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefvalMejorasVias13
{
    public int Id { get; set; }

    public int AnnoFiscal { get; set; }

    public string? Unidad { get; set; }

    public double? L10 { get; set; }

    public double? MaxValor { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual RefMejorasVias13 IdNavigation { get; set; } = null!;
}
