using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class PdHistorium
{
    public int Id { get; set; }

    public int IdPropiedad { get; set; }

    public int? TipoMovimiento { get; set; }

    public string? Observaciones { get; set; }

    public int? IdTransaccionIneter { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual PdPropiedade IdPropiedadNavigation { get; set; } = null!;

    public virtual ICollection<PdHistoriaDetalle> PdHistoriaDetalles { get; set; } = new List<PdHistoriaDetalle>();
}
