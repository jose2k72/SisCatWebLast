using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class XHPdHistorium
{
    public int AId { get; set; }

    public int? Id { get; set; }

    public int IdPropiedad { get; set; }

    public int? RefTipoMovimiento { get; set; }

    public string? Observaciones { get; set; }

    public int? IdTransaccionIneter { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }
}
