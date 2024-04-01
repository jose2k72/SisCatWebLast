using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefvalNivelTerreno306
{
    public int Id { get; set; }

    public int AnnoFiscal { get; set; }

    public double? Coeficiente { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual RefNivelTerreno306 IdNavigation { get; set; } = null!;
}
