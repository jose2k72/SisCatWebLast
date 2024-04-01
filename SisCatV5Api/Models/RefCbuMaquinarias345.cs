using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefCbuMaquinarias345
{
    public int Id { get; set; }

    public string Siglas { get; set; } = null!;

    public string? Descripcion { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public byte? Activa { get; set; }

    public virtual OprOperadoresAlfanumerico? IdOperadorNavigation { get; set; }

    public virtual ICollection<RefvalCbuMaquinarias345> RefvalCbuMaquinarias345s { get; set; } = new List<RefvalCbuMaquinarias345>();
}
