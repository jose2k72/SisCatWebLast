using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class VcalcEdificacione
{
    public int Id { get; set; }

    public int? IdEdificacion { get; set; }

    public int AnnoFiscal { get; set; }

    public int? RefTipoConstruccion { get; set; }

    public double? Superficie { get; set; }

    public double? CostoBasicoUnitario { get; set; }

    public double? ValorBruto { get; set; }

    public double? ValorNeto { get; set; }

    public double? ValorMejoras { get; set; }

    public double? ValorMaquinarias { get; set; }

    public double? SupSublote { get; set; }

    public double? SuperficieComun { get; set; }

    public double? ValorBrutoComun { get; set; }

    public double? Factor { get; set; }

    public double? FactorMj5 { get; set; }

    public double? FactorDestino { get; set; }

    public double? C1cieloRaso { get; set; }

    public double? C2artefElectricos { get; set; }

    public double? C3paredExterior { get; set; }

    public double? C4paredInterior { get; set; }

    public double? C5acabInterior { get; set; }

    public double? C6cubierta { get; set; }

    public double? C62estructTecho { get; set; }

    public double? C7acabExterior { get; set; }

    public double? C8pisos { get; set; }

    public double? C9puertas { get; set; }

    public double? C10ventanas { get; set; }

    public double? C11sanitarios { get; set; }

    public double? C12agua { get; set; }

    public double? C13alcantarillado { get; set; }

    public double? C14electricidad { get; set; }

    public double? C15gas { get; set; }

    public double? C16telefono { get; set; }

    public double? C17habitaciones { get; set; }

    public double? C18aseos { get; set; }

    public double? C19bannos { get; set; }

    public double? C20total { get; set; }

    public double? C25estrTecho { get; set; }

    public double? C26entrepiso { get; set; }

    public bool? EsCalculado { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }
}
