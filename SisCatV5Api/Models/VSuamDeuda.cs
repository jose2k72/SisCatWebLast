using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class VSuamDeuda
{
    public int Id { get; set; }

    public string? CodigoSisCat { get; set; }

    public int? AnnoFiscal { get; set; }

    public double? Deuda { get; set; }

    public double? Multa { get; set; }
}
