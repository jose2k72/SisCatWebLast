using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class VcalcRetencione
{
    public int Id { get; set; }

    public int? AnnoFiscal { get; set; }

    public int? IdPropiedad { get; set; }

    public string? CodigoSisCat { get; set; }

    public bool? RetencionActiva { get; set; }

    public string? CausaSoporte { get; set; }
}
