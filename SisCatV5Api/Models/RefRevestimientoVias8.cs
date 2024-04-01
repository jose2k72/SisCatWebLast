using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefRevestimientoVias8
{
    public int Id { get; set; }

    public string? Descripcion { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public string Siglas { get; set; } = null!;

    public byte? Activa { get; set; }

    public virtual OprOperadoresAlfanumerico? IdOperadorNavigation { get; set; }

    public virtual ICollection<LnkPropiedadesColindancia> LnkPropiedadesColindancia { get; set; } = new List<LnkPropiedadesColindancia>();

    public virtual ICollection<MzViasLugare> MzViasLugares { get; set; } = new List<MzViasLugare>();

    public virtual ICollection<RefvalRevestimientoVias8> RefvalRevestimientoVias8s { get; set; } = new List<RefvalRevestimientoVias8>();
}
