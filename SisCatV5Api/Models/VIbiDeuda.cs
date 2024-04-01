using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class VIbiDeuda
{
    public string? CodigoSisCat { get; set; }

    public int? AnnoFiscal { get; set; }

    public double? Deuda { get; set; }

    public double? Multa { get; set; }
}
