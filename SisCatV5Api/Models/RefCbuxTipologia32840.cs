using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefCbuxTipologia32840
{
    public int Id { get; set; }

    public int? AnnoFiscal { get; set; }

    public int TipologiaEdificacion { get; set; }

    public string? Descripcion { get; set; }

    public int? VidaUtil { get; set; }

    public double? Cbu { get; set; }

    public int? PuntajeMinimo { get; set; }

    public int? PuntajeMaximo { get; set; }

    public DateTime? FechaValor { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public double? CbuMercado { get; set; }

    public virtual OprOperadoresAlfanumerico? IdOperadorNavigation { get; set; }
}
