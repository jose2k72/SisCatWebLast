using System;
using System.Collections.Generic;

namespace SisCatV5Api.Models;

public partial class RefParedesExteriores316
{
    public int Id { get; set; }

    public string Siglas { get; set; } = null!;

    public string? Descripcion { get; set; }

    public int? IdOperador { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public byte? Activa { get; set; }

    public virtual ICollection<EdEdificacione> EdEdificaciones { get; set; } = new List<EdEdificacione>();

    public virtual OprOperadoresAlfanumerico? IdOperadorNavigation { get; set; }

    public virtual ICollection<RefvalParedesExteriores316> RefvalParedesExteriores316s { get; set; } = new List<RefvalParedesExteriores316>();
}
