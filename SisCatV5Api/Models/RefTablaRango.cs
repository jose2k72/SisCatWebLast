using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefTablaRango
{
    public int Id { get; set; }

    public int? AnnoFiscal { get; set; }

    public string RangoId { get; set; } = null!;

    public double? Minimo { get; set; }

    public double? Maximo { get; set; }

    public double? Puntos { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public byte? Activa { get; set; }
}
