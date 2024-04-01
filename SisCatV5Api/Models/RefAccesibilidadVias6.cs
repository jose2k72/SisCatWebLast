using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefAccesibilidadVias6
{
    public int Id { get; set; }

    public string Siglas { get; set; } = null!;

    public string? Descripcion { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public byte? Activa { get; set; }

    public virtual OprOperadoresAlfanumerico? IdOperadorNavigation { get; set; }

    public virtual ICollection<MzViasLugare> MzViasLugares { get; set; } = new List<MzViasLugare>();

    public virtual ICollection<RefvalAccesibilidadVias6> RefvalAccesibilidadVias6s { get; set; } = new List<RefvalAccesibilidadVias6>();
}
