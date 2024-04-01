using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefvalZonasValor12
{
    public int Id { get; set; }

    public int AnnoFiscal { get; set; }

    public string? CodigoPavimento { get; set; }

    public double? ValorPavimento { get; set; }

    public string? CodigoSuelo { get; set; }

    public double? ValorSuelo { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public double? ValorpavimentoMercado { get; set; }

    public double? ValorsueloMercado { get; set; }

    public double? ValorArriendo { get; set; }

    public double? ValorArriendoTemporal { get; set; }
}
