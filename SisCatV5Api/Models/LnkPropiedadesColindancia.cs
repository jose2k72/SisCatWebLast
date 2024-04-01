using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class LnkPropiedadesColindancia
{
    public int Id { get; set; }

    public int? IdPropiedad { get; set; }

    public int? IdVia { get; set; }

    public double? LongitudFrente { get; set; }

    public int? Porciento { get; set; }

    public int? RefRevestimientoCalzada { get; set; }

    public byte? AccesoPrincipal { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public virtual OprOperadoresAlfanumerico? IdOperadorNavigation { get; set; }

    public virtual PdPropiedade? IdPropiedadNavigation { get; set; }

    public virtual MzViasLugare? IdViaNavigation { get; set; }

    public virtual RefRevestimientoVias8? RefRevestimientoCalzadaNavigation { get; set; }
}
