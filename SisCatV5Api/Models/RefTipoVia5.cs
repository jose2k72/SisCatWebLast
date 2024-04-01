using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefTipoVia5
{
    public int Id { get; set; }

    public string Siglas { get; set; } = null!;

    public int? IdClaseVia { get; set; }

    public string? SiglasClaseVia { get; set; }

    public string? Descripcion { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public byte? Activa { get; set; }

    public virtual RefClaseVia4? IdClaseViaNavigation { get; set; }

    public virtual OprOperadoresAlfanumerico? IdOperadorNavigation { get; set; }

    public virtual ICollection<MzViasLugare> MzViasLugares { get; set; } = new List<MzViasLugare>();

    public virtual ICollection<RefvalTipoVia5> RefvalTipoVia5s { get; set; } = new List<RefvalTipoVia5>();
}
