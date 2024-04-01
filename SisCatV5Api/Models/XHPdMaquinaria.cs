using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class XHPdMaquinaria
{
    public int AId { get; set; }

    public int? Id { get; set; }

    public Guid? CodigoSisCat { get; set; }

    public int? IdPropiedad { get; set; }

    public int? IdEdificacion { get; set; }

    public int? IdBcc { get; set; }

    public string? Descripcion { get; set; }

    public string? Marca { get; set; }

    public string? NumeroSerie { get; set; }

    public string? Modelo { get; set; }

    public string? Capacidad { get; set; }

    public string? FuenteEnergia { get; set; }

    public int? RefEstado { get; set; }

    public double? Costo { get; set; }

    public double? VidaUtil { get; set; }

    public int? AnnoInstalacion { get; set; }

    public int? MesInstalacion { get; set; }

    public int? AnnoRefaccion { get; set; }

    public int? MesRefaccion { get; set; }

    public double? PorcientoRefaccion { get; set; }

    public int? RefMoneda { get; set; }

    public string? Observaciones { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public int? IdValuador { get; set; }

    public DateTime? FechaValuacion { get; set; }
}
