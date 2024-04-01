using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefvalTipoVia5
{
    public int Id { get; set; }

    public double? L1 { get; set; }

    public int Annofiscal { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual RefTipoVia5 IdNavigation { get; set; } = null!;
}
