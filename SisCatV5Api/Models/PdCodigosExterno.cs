using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class PdCodigosExterno
{
    public int Id { get; set; }

    public string? CodigoSisCat { get; set; }

    public string? Origen { get; set; }

    public string? Codigo { get; set; }

    public string? Estado { get; set; }

    public string? Observaciones { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }
}
