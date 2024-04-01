using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefvalMejorasEdificacione
{
    public int Id { get; set; }

    public int AnnoFiscal { get; set; }

    public string? Unidad { get; set; }

    public double? Valor { get; set; }

    public int? VidaUtil { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public double? ValorMercado { get; set; }

    public virtual RefMejorasEdificaciones328 IdNavigation { get; set; } = null!;
}
