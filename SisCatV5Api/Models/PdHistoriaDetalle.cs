using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class PdHistoriaDetalle
{
    public int Id { get; set; }

    public int IdTransaccion { get; set; }

    public int? IdPropiedadOrigen { get; set; }

    public string? CodigoSisCatOrigen { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual PdPropiedade? IdPropiedadOrigenNavigation { get; set; }

    public virtual PdHistorium IdTransaccionNavigation { get; set; } = null!;
}
