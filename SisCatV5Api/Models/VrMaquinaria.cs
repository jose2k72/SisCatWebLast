using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class VrMaquinaria
{
    public int Idpredio { get; set; }

    public string? CodigoSisCat { get; set; }

    public string? Descripcion { get; set; }

    public string? Operadores { get; set; }

    public int? AnnoInstalacion { get; set; }

    public int? AnnoRefaccion { get; set; }

    public double? PorcientoRefaccion { get; set; }

    public double Costo { get; set; }

    public double? VidaUtil { get; set; }

    public string? Marca { get; set; }

    public string? NumeroSerie { get; set; }

    public string? Modelo { get; set; }

    public string? Capacidad { get; set; }

    public string? FuenteEnergia { get; set; }

    public double? ValorNeto { get; set; }

    public string? EstadoConservacion { get; set; }
}
