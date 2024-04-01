using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefvalFormasTerreno303
{
    public int Id { get; set; }

    public int AnnoFiscal { get; set; }

    public double? K2 { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual RefFormasTerreno303 IdNavigation { get; set; } = null!;
}
